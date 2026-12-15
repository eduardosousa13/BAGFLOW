"""Builds validation/BAGFLOW_validation.ipynb from source cells (kept here so the notebook is reviewable as code).

    python validation/build_notebook.py
    python -m jupyter nbconvert --to notebook --execute --inplace validation/BAGFLOW_validation.ipynb
"""
import os

import nbformat as nbf

HERE = os.path.dirname(os.path.abspath(__file__))
cells = []


def md(text):
    cells.append(nbf.v4.new_markdown_cell(text.strip()))


def code(text):
    cells.append(nbf.v4.new_code_cell(text.strip()))


md(r"""
# BAGFLOW — validação estatística das cinco variáveis aleatórias (M5)

As secções de validação leem **dados exportados pelo Unity** (motor M3 real + geradores M2 reais, Unity 6000.6.7f1)
pelo exportador C# `SimulationExporter` / `ValidationBatchRunner` (ver `docs/M5_VALIDATION_EXPORT.md`).
A secção didática usa referências Python identificadas, sem as misturar com os CSV reais. Se a pasta `validation/data/unity` não existir, o notebook pára e indica como gerá-la.

| Conjunto | Origem | Uso |
|---|---|---|
| `example_seed42_n60` | 1 execução, parâmetros aprovados, seed 42 (formato `bags.csv`/`events.csv`/`config.json`) | integridade, fila, bloqueios de uma execução |
| `samples_n500` | 25 execuções × 500 malas, seeds 1000–1024 | amostras **brutas** Triangular, Exponencial, Normal truncada |
| `binomial_n60` | 2 000 execuções completas N=60, p=0,08, seeds 100000–101999 | Binomial (1 valor por execução) e Poisson (janelas fixas) |
| `scenario_*` | 300 execuções por cenário | comparação de cenários (não substituem os parâmetros aprovados) |

Fórmulas: `docs/MATH_MODELS.md`; implementação em `validation/bagflow_analysis.py` (testada em `test_analysis.py`).
**Estado de execução:** resultados históricos de 22/10 em células idênticas podem ser preservados; células novas/alteradas exigem nova execução.
Convenções: tempo em s, peso em kg; FDP/FMP teóricas sobrepostas a histogramas normalizados; FDPC empírica vs teórica;
erros-padrão de grandes amostras (z = (estimativa − teoria)/EP).
""")

code(r"""
import os, sys, json, math
import numpy as np
import pandas as pd
import matplotlib
import matplotlib.pyplot as plt
from matplotlib.ticker import MaxNLocator

HERE = os.path.abspath("") if os.path.basename(os.path.abspath("")) == "validation" else os.path.join(os.path.abspath(""), "validation")
sys.path.insert(0, HERE)
import bagflow_analysis as ba
import reference_samplers as ref
import random

DATA = os.path.join(HERE, "data", "unity")
FIG = os.path.join(HERE, "figures")
os.makedirs(FIG, exist_ok=True)
if not os.path.isdir(os.path.join(DATA, "example_seed42_n60")):
    raise SystemExit("Sem exportações Unity em validation/data/unity. Gerar com: Unity > BAGFLOW > M5 > Generate validation data "
                     "(ou -executeMethod AirportBaggageSimulator.EditorTools.ValidationDataMenu.GenerateBatch).")

plt.rcParams.update({"figure.dpi": 110, "axes.grid": True, "grid.alpha": 0.3, "axes.spines.top": False, "axes.spines.right": False})
C_EMP, C_TH = "#3D8BFD", "#D9480F"
pd.set_option("display.float_format", lambda v: f"{v:.4f}")

def save(fig, name):
    fig.tight_layout()
    fig.savefig(os.path.join(FIG, name + ".png"), dpi=130)
    plt.show()

print("numpy", np.__version__, "| pandas", pd.__version__, "| matplotlib", matplotlib.__version__)
""")

md(r"""
## 0. Construção didática a partir de uniformes
Estas amostras **Python de referência** usam `random.Random`, não SplitMix64 e não são exportações Unity.
Servem para explicar `validation/reference_samplers.py`; as secções seguintes validam exclusivamente os CSV do motor.
No C#, os mecanismos correspondem aos geradores em `Assets/Scripts/Probability`.

* Triangular: para U∈(0,1), q=(c−a)/(b−a), usar a+√(U(b−a)(c−a)) se U<q;
  caso contrário b−√((1−U)(b−a)(b−c)). É a inversa da FDPC por ramos.
* Exponencial: T=−ln(1−U)/λ (transformada inversa).
* Normal truncada: Box–Muller Z=√(−2 ln U₁) cos(2πU₂), W=μ+σZ;
  rejeitar W fora de [L,H] e repetir. Não fazer clamp.
* Binomial: Aᵢ=1{Uᵢ<p}; K=Σ Aᵢ. No motor soma decisões reais de inspeção.
* Poisson: intervalos Eᵢ=−ln(1−Uᵢ)/λ, instantes Sₖ=Σ Eᵢ;
  N(T)=#{k:Sₖ<T}. São ocorrências numa janela fixa, não uma contagem sorteada de novo.
""")

code(r"""
# Referência independente, parâmetros aprovados, seed fixa; nunca alimenta os testes aos CSV.
rng_ref = random.Random(42)
didactic = {
    "Triangular (s)": [ref.triangular(rng_ref, 6, 9, 13) for _ in range(1000)],
    "Exponencial (s)": [ref.exponential(rng_ref, 1/8) for _ in range(1000)],
    "Normal truncada (kg)": [ref.truncated_normal(rng_ref, 18, 4, 5, 32) for _ in range(1000)],
    "Binomial (60, 0.08)": [ref.binomial_batch(rng_ref, 60, .08) for _ in range(1000)],
    "Poisson (120 s)": [len(ref.poisson_events(rng_ref, 1/120, 120)) for _ in range(1000)],
}
pd.DataFrame(didactic).describe().T
""")

md("## 1. Dados e proveniência")

code(r"""
example = ba.load_export(os.path.join(DATA, "example_seed42_n60"))
samples = ba.load_batch(os.path.join(DATA, "samples_n500"))
binom = ba.load_batch(os.path.join(DATA, "binomial_n60"))
scen_exp = ba.load_batch(os.path.join(DATA, "scenario_exponential_arrivals"))
scen_nob = ba.load_batch(os.path.join(DATA, "scenario_no_blockages"))

prov = pd.DataFrame([
    {"conjunto": "example_seed42_n60", "execuções": 1, "seeds": example.config["seed"], "N": example.parameters["BaggageCount"],
     "PRNG": example.config["prng_algorithm"], "versão app": example.config["app_version"], "exportado (UTC)": example.config["exported_utc"]},
    *[{"conjunto": b.meta["name"], "execuções": b.meta["runs"], "seeds": f'{b.meta["first_seed"]}–{b.meta["last_seed"]}',
       "N": b.template["BaggageCount"], "PRNG": b.meta["prng_algorithm"], "versão app": b.meta["app_version"],
       "exportado (UTC)": b.meta["created_utc"]} for b in (samples, binom, scen_exp, scen_nob)]])
prov
""")

code(r"""
print("Parâmetros aprovados (config.json da execução exemplo):")
pd.Series(example.parameters).to_frame("valor")
""")

md("### Integridade dos ficheiros exportados")

code(r"""
problems = ba.check_export(example)
print("Execução exemplo:", "consistente" if not problems else problems)
for b in (samples, binom, scen_exp, scen_nob):
    runs = b.runs
    per_seed = b.bags.groupby("seed")["flagged"].sum().astype(int)
    assert (runs.completed == runs.n).all() and (runs.approved + runs.flagged == runs.n).all()
    assert (per_seed.reindex(runs.seed).to_numpy() == runs.flagged.to_numpy()).all()
    assert (b.blockages.groupby("seed").size().reindex(runs.seed, fill_value=0).to_numpy() == runs.blockage_occurrences.to_numpy()).all()
    print(f'{b.meta["name"]}: {len(runs)} execuções completas; Approved+Flagged = N; sinalizadas = soma das Bernoulli; '
          f'ocorrências = linhas de blockages.csv ({len(b.blockages)})')
""")

md(r"""
## 2. Funções de apoio aos gráficos
Cada variável contínua: (a) histograma normalizado em densidade + FDP teórica; (b) FDPC empírica vs teórica.
Para variáveis discretas: frequências relativas vs FMP e FDPC em escada.
""")

code(r"""
def continuous_validation(x, law, title, unit, fname, bins=50, value_range=None, extra=None, style="points"):
    x = np.asarray(x, float)
    fig, (a1, a2) = plt.subplots(1, 2, figsize=(11, 3.8))
    dens, edges = ba.density_histogram(x, bins=bins, value_range=value_range)
    if style == "points":
        a1.plot((edges[:-1] + edges[1:]) / 2, dens, "o", ms=3, color=C_EMP,
                label=f"densidade por bin (n={len(x)})")
    else:
        a1.bar(edges[:-1], dens, width=np.diff(edges), align="edge", color=C_EMP, alpha=.55,
               label=f"histograma normalizado (n={len(x)})")
    grid = np.linspace(edges[0], edges[-1], 600)
    a1.plot(grid, law.pdf(grid), color=C_TH, lw=2, label="FDP teórica")
    if extra: extra(a1, grid)
    a1.set(title=f"{title}: densidade", xlabel=unit, ylabel="densidade"); a1.legend(fontsize=8)
    xs, f = ba.ecdf(x)
    a2.step(xs, f, where="post", color=C_EMP, label="FDPC empírica")
    a2.plot(grid, law.cdf(grid), color=C_TH, lw=1.5, ls="--", label="FDPC teórica")
    a2.set(title=f"{title}: FDPC", xlabel=unit, ylabel="F(x)"); a2.legend(fontsize=8)
    save(fig, fname)
    print(f"Área do histograma = {(dens * np.diff(edges)).sum():.6f}")
    ks = ba.ks_test(x, law.cdf)
    print(f"Kolmogorov–Smirnov: D = {ks.statistic:.4f}, p-valor = {ks.pvalue:.3f}")
    return ba.compare_moments(title, x, law.mean, law.var)

def discrete_validation(counts, pmf, title, fname, label):
    counts = np.asarray(counts, int)
    kmax = int(max(counts.max(), np.searchsorted(np.cumsum(pmf(np.arange(400))), 1 - 1e-6)))
    ks = np.arange(kmax + 1)
    fig, (a1, a2) = plt.subplots(1, 2, figsize=(11, 3.8))
    a1.plot(ks, ba.relative_frequencies(counts, ks), "o", color=C_EMP, label=f"frequência relativa ({len(counts)} {label})")
    a1.plot(ks, pmf(ks), ".-", color=C_TH, alpha=0.8, label="FMP teórica")
    a1.set(title=f"{title}: FMP", xlabel="k", ylabel="P(K = k)"); a1.legend(fontsize=8)
    emp = np.array([(counts <= k).mean() for k in ks])
    a2.step(ks, emp, where="post", color=C_EMP, label="FDPC empírica")
    a2.step(ks, np.cumsum(pmf(ks)), where="post", color=C_TH, ls="--", label="FDPC teórica")
    a2.set(title=f"{title}: FDPC", xlabel="k", ylabel="F(k)"); a2.legend(fontsize=8)
    for ax in (a1, a2): ax.xaxis.set_major_locator(MaxNLocator(integer=True))
    save(fig, fname)
    stat, dof, p = ba.chi_square_discrete(counts, pmf, kmax)
    print(f"Qui-quadrado (células com esperado ≥ 5): X² = {stat:.2f}, gl = {dof}, p-valor = {p:.3f}")

moments = []
""")

md(r"""
### Amostras geradas em Python: confronto visual por variável
Os pontos seguintes mostram apenas as referências a partir de uniformes. As densidades contínuas
são frequências relativas divididas pela largura dos bins; nas discretas usam-se frequências por inteiro.
Estes gráficos não substituem a validação do motor nas secções seguintes.
""")

code(r"""
reference_continuous = [
    ("Triangular (s)", ba.Triangular(6, 9, 13)),
    ("Exponencial (s)", ba.Exponential(1/8)),
    ("Normal truncada (kg)", ba.TruncatedNormal(18, 4, 5, 32)),
]
fig, axes = plt.subplots(3, 1, figsize=(10, 9))
for ax, (name, law) in zip(axes, reference_continuous):
    values = np.asarray(didactic[name])
    density, edges = ba.density_histogram(values, bins=35)
    ax.plot((edges[:-1]+edges[1:])/2, density, "o", ms=3, label="Python de referência: densidade por bin")
    grid = np.linspace(edges[0], edges[-1], 500)
    ax.plot(grid, law.pdf(grid), label="FDP teórica")
    ax.set(title=name, xlabel=name, ylabel="densidade"); ax.legend(fontsize=8)
save(fig, "ref_geradores_continuos")
fig, axes = plt.subplots(2, 1, figsize=(10, 6))
for ax, name, pmf in [(axes[0], "Binomial (60, 0.08)", lambda k: ba.binomial_pmf(k, 60, .08)),
                       (axes[1], "Poisson (120 s)", lambda k: ba.poisson_pmf(k, 1))]:
    values = np.asarray(didactic[name], int)
    support = np.arange(max(12, values.max()) + 1)
    ax.plot(support, ba.relative_frequencies(values, support), "o", label="Python de referência: frequência relativa")
    ax.plot(support, pmf(support), ".-", label="FMP teórica")
    ax.xaxis.set_major_locator(MaxNLocator(integer=True))
    ax.set(title=name, xlabel="k", ylabel="P(K=k)"); ax.legend(fontsize=8)
save(fig, "ref_geradores_discretos")
""")

md(r"""
## 3. VA1 — tempo **nominal** de transporte, Triangular(a, c, b)
Amostra bruta `nominal_transport_s` (sorteada pelo motor no início). O tempo **observado** no tapete inclui paragens por
bloqueio e a discretização Δt; não é Triangular e mostra-se apenas para contraste.
""")

code(r"""
p = samples.template
tri = ba.Triangular(p["TransportMinSeconds"], p["TransportModeSeconds"], p["TransportMaxSeconds"])
print(f"a={tri.a}, c={tri.c}, b={tri.b}:  E[T]=(a+b+c)/3={tri.mean:.4f} s   Var(T)=(a²+b²+c²-ab-ac-bc)/18={tri.var:.4f} s²")
def observed_overlay(ax, grid):
    obs = samples.bags.observed_transport_s.dropna()
    ax.hist(obs[obs < tri.b + 30], bins=80, density=True, histtype="step", color="0.35", label="observado (com bloqueios) — contraste")
moments.append(continuous_validation(samples.bags.nominal_transport_s, tri, "Triangular — transporte nominal", "s",
                                     "va1_triangular", bins=45, value_range=(tri.a, tri.b), extra=observed_overlay))
""")

md(r"""
## 4. VA2 — duração sorteada da inspeção, Exponencial(λI = 1/8 s⁻¹)
Amostra bruta `inspection_s` (sorteada quando a inspeção começa). A duração efetiva no scanner é arredondada ao tick;
por isso valida-se a amostra bruta.
""")

code(r"""
expo = ba.Exponential(1 / p["MeanInspectionSeconds"])
print(f"λ={expo.rate:.5f} s⁻¹:  E[T]=1/λ={expo.mean:.4f} s   Var(T)=1/λ²={expo.var:.4f} s²")
moments.append(continuous_validation(samples.bags.inspection_s, expo, "Exponencial — inspeção", "s",
                                     "va2_exponencial", bins=60, value_range=(0, 60)))
""")

md(r"""
### Inspeção ≠ espera na fila ≠ tempo total
A espera `queue_wait_s = scan_start − queue_enter` e o tempo no sistema `total_s = complete − arrival` resultam da
dinâmica da fila (chegadas a cada 5 s, serviço médio 8 s ⇒ sistema sobrecarregado, ρ = 1,6) e **não** seguem a
Exponencial(1/8). Não são sorteados.
""")

code(r"""
b = samples.bags
fig, axes = plt.subplots(3, 1, figsize=(10, 8))
for ax, (col, lab, c) in zip(axes, [("inspection_s", "inspeção (sorteada)", C_EMP), ("queue_wait_s", "espera na fila (derivada)", "#F2B33D"), ("total_s", "tempo total (derivado)", "#2FBF71")]):
    ax.hist(b[col].dropna(), bins=120, density=True, histtype="step", lw=1.6, color=c, label=lab)
    ax.set(xlabel="s", ylabel="densidade", title=lab)
    ax.legend(fontsize=8)
grid = np.linspace(0, b.inspection_s.max(), 400)
axes[0].plot(grid, expo.pdf(grid), color=C_TH, ls="--", label="FDP Exp(1/8)")
axes[0].legend(fontsize=8)
save(fig, "va2_tempos_distintos")
pd.DataFrame({c: b[c].describe() for c in ["inspection_s", "queue_wait_s", "total_s"]}).T
""")

md(r"""
## 5. VA3 — peso, Normal truncada(μ=18, σ=4, L=5, H=32)
Comparação com a normal **condicionada** a [L, H] (fórmulas de `MATH_MODELS.md`, Φ avaliada com `scipy.special.ndtr`
e, para intervalos na cauda direita, pela função de sobrevivência). A normal não truncada aparece só como contraste.
""")

code(r"""
tn = ba.TruncatedNormal(p["WeightBaseMeanKg"], p["WeightBaseStdKg"], p["MinWeightKg"], p["MaxWeightKg"])
print(f"α={tn.alpha:.4f}, β={tn.beta:.4f}, Z=Φ(β)-Φ(α)={tn.z:.8f}")
print(f"E[W] truncada = {tn.mean:.6f} kg (μ = {tn.mu})   Var(W) truncada = {tn.var:.6f} kg² (σ² = {tn.sigma**2})")
def plain_normal(ax, grid):
    ax.plot(grid, np.exp(-0.5 * ((grid - tn.mu) / tn.sigma) ** 2) / (tn.sigma * math.sqrt(2 * math.pi)), color="0.4", ls=":", label="normal NÃO truncada (contraste)")
w = samples.bags.weight_kg
print(f"mínimo observado {w.min():.3f} kg, máximo {w.max():.3f} kg (todos em [L, H])")
print(f"Massa removida pela truncagem: 1 - Z = {1 - tn.z:.5f}; por isso a normal original quase coincide com a truncada neste perfil.")
moments.append(continuous_validation(w, tn, "Normal truncada — peso", "kg", "va3_normal_truncada", bins=54,
                                     value_range=(tn.low, tn.high), extra=plain_normal))
""")

md(r"""
## 6. VA4 — número de malas sinalizadas por execução, Binomial(N=60, p=0,08)
Cada execução completa dá **uma** observação $N_S=\sum_{i=1}^{60} A_i$ (soma das decisões Bernoulli tomadas pelo motor).
Usam-se 2 000 execuções independentes (seeds distintas, N e p fixos). Não há sorteios adicionais de contagens.
""")

code(r"""
counts, n, prob = ba.binomial_counts(binom.runs)
print(f"{len(counts)} execuções; N={n}, p={prob}:  E[N_S]=np={n*prob:.4f}   Var(N_S)=np(1-p)={n*prob*(1-prob):.4f}")
discrete_validation(counts, lambda k: ba.binomial_pmf(k, n, prob), "Binomial — sinalizadas por execução", "va4_binomial", "execuções")
moments.append(ba.compare_moments("Binomial — N_S", counts, n * prob, n * prob * (1 - prob)))
print(f"Execução exemplo (seed 42): N_S = {int(example.bags.flagged.sum())} — apenas UMA observação da Binomial(60, 0,08).")
""")

md(r"""
## 7. VA5 — ocorrências de bloqueio, processo de Poisson (λB = 1/120 s⁻¹)
Usam-se os instantes matemáticos `scheduled_time_s` dos eventos `BlockageOccurrence` (incluindo ocorrências durante uma
paragem já ativa). Contagens em janelas **fixas** de T = 120 s em [0, 240 s): com chegadas constantes a última mala chega
aos 295 s, logo **todas** as execuções observam esse horizonte por completo e cada janela tem a mesma exposição.
Não se usa o total de bloqueios por execução (duração variável).
""")

code(r"""
rate = binom.template["BlockageRatePerSecond"]
print(f"duração mínima das execuções = {binom.runs.end_time_s.min():.1f} s (≥ 240 s)")
for T, H in [(120, 240), (60, 240)]:
    w_counts = ba.poisson_window_counts(binom.blockages, binom.runs, T, H)
    print(f"T={T} s: {len(w_counts)} janelas, λT = {rate*T:.4f}, média = {w_counts.mean():.4f}, variância = {w_counts.var(ddof=1):.4f}")
windows = ba.poisson_window_counts(binom.blockages, binom.runs, 120, 240)
discrete_validation(windows, lambda k: ba.poisson_pmf(k, rate * 120), "Poisson — ocorrências em janelas de 120 s", "va5_poisson", "janelas")
moments.append(ba.compare_moments("Poisson — N_B(120 s)", windows, rate * 120, rate * 120))
""")

code(r"""
fig, (a1, a2) = plt.subplots(1, 2, figsize=(11, 3.6))
for seed in binom.runs.seed[:8]:
    t = np.sort(binom.blockages.loc[binom.blockages.seed == seed, "scheduled_time_s"].to_numpy())
    a1.step(np.concatenate([[0], t]), np.arange(len(t) + 1), where="post", lw=1, alpha=0.7)
tt = np.linspace(0, binom.runs.end_time_s.max(), 50); a1.plot(tt, rate * tt, color=C_TH, lw=2, ls="--", label="E[N(t)] = λt")
a1.set(title="Ocorrências acumuladas N(t)\n8 execuções", xlabel="tempo simulado (s)", ylabel="N(t)"); a1.legend(fontsize=8)
a2.scatter(binom.runs.end_time_s, binom.runs.blockage_occurrences, s=5, alpha=0.3, color=C_EMP)
a2.set(title="Total depende da duração\nNão é Poisson de exposição fixa", xlabel="duração da execução (s)", ylabel="ocorrências")
save(fig, "va5_poisson_processo")
""")

md(r"""
### Ocorrências Poisson ≠ inícios de paragem ≠ tempo parado (execução exemplo)
Uma ocorrência durante uma paragem ativa prolonga-a (max(fim, t+d)) mas não cria nova paragem.
""")

code(r"""
ev = example.events
stops = ba.stoppage_intervals(ev)
pd.DataFrame({"ocorrências Poisson (BlockageOccurrence)": [(ev.event_type == "BlockageOccurrence").sum()],
              "inícios de paragem (BlockageStarted)": [(ev.event_type == "BlockageStarted").sum()],
              "duração total das paragens [s]": [float((stops[:, 1] - stops[:, 0]).sum()) if len(stops) else 0.0]})
""")

md("## 8. Resumo — momentos teóricos vs amostrais")

code(r"""
summary = pd.DataFrame([m.row() for m in moments]).set_index("variável")
summary
""")

code(r"""
print("|z| < 3 em todas as linhas:", bool((summary[["z(média)", "z(var)"]].abs() < 3).all().all()))
""")

md(r"""
## 9. Análise operacional
Tudo o que segue é **derivado** dos registos exportados (timestamps discretizados ao tick Δt = 0,1 s), não sorteado.
""")

code(r"""
times, lengths = ba.queue_length_series(example.events)
end = example.events.time_s.max()
fig, ax = plt.subplots(figsize=(11, 3.2))
ax.step(times, lengths, where="post", color=C_EMP)
for s, e in ba.stoppage_intervals(example.events):
    ax.axvspan(s, e, color=C_TH, alpha=0.15)
ax.set(title="Comprimento da fila do scanner — execução exemplo (faixas: tapete parado)", xlabel="tempo simulado (s)", ylabel="malas na fila")
save(fig, "op_fila_exemplo")
print(f"Comprimento médio da fila (média temporal) = {ba.time_average(times, lengths, end):.2f}; máximo = {lengths.max()}")
""")

code(r"""
r = binom.runs
fig, axs = plt.subplots(1, 3, figsize=(12, 3.4))
axs[0].hist(binom.bags.total_s.dropna(), bins=80, color=C_EMP, alpha=0.7); axs[0].set(title="Tempo total no sistema (todas as malas)", xlabel="s")
axs[1].hist(binom.bags.queue_wait_s.dropna(), bins=80, color="#F2B33D", alpha=0.8); axs[1].set(title="Espera na fila", xlabel="s")
axs[2].hist(r.scanner_utilization, bins=40, color="#B26CFF", alpha=0.8); axs[2].set(title="Utilização do scanner por execução", xlabel="fração")
save(fig, "op_distribuicoes")
r[["end_time_s", "approved", "flagged", "blockage_occurrences", "blocked_seconds", "mean_queue_wait_s", "mean_total_s", "scanner_utilization"]].describe().T
""")

md("## 10. Comparação de cenários (300–2000 execuções cada)")

code(r"""
scen = {"aprovado (chegadas constantes)": binom.runs, "chegadas exponenciais": scen_exp.runs, "sem bloqueios (λB=0)": scen_nob.runs}
cols = ["mean_queue_wait_s", "mean_total_s", "scanner_utilization", "end_time_s", "blocked_seconds", "flagged"]
table = pd.DataFrame({name: runs[cols].mean() for name, runs in scen.items()}).T
table.columns = ["espera média [s]", "tempo total médio [s]", "utilização", "duração [s]", "tempo bloqueado [s]", "sinalizadas"]
se = pd.DataFrame({name: runs[cols].std(ddof=1) / math.sqrt(len(runs)) for name, runs in scen.items()}).T
table.insert(1, "EP espera", se["mean_queue_wait_s"]); table.insert(3, "EP total", se["mean_total_s"])
table.insert(0, "execuções", [len(runs) for runs in scen.values()])
print("Médias por execução; EP = erro-padrão da média entre execuções. Estes conjuntos históricos usam seeds diferentes; a comparação emparelhada aparece abaixo.")
fig, axs = plt.subplots(1, 2, figsize=(11, 3.6))
axs[0].boxplot([runs.mean_total_s for runs in scen.values()], tick_labels=list(scen.keys())); axs[0].set(title="Tempo total médio por execução", ylabel="s")
axs[1].boxplot([runs.end_time_s for runs in scen.values()], tick_labels=list(scen.keys())); axs[1].set(title="Duração da execução", ylabel="s")
for a in axs: a.tick_params(axis="x", labelsize=7)
save(fig, "op_cenarios")
table
""")

md(r"""
### Cenários adicionais emparelhados (opcional, separado do histórico)
Gerar no Unity: **BAGFLOW → M5 → Generate additional paired scenarios**, ou batch
`-executeMethod AirportBaggageSimulator.EditorTools.ValidationDataMenu.GenerateAdditionalScenarios`.
O destino por defeito é `validation/data/unity/additional_paired`; deve ser **novo**.
O conjunto incluído em 15/12 foi executado diretamente com o motor/exportador C# no Mono fornecido pelo Unity,
fora do Editor; o campo `app_version` contém `BAGFLOW-domain-Mono-2026-12-15` e `provenance.json` regista esta origem.
Não corresponde a um novo ensaio gráfico ou Test Runner Unity.
Todos os cenários usam as mesmas 300 seeds (400000–400299), permitindo diferenças por seed.
Baixa procura: intervalo médio 10 s, serviço 8 s, ρ=0,8; frequente: λB=1/20 s⁻¹.
Perfis service4: intervalo 5 s, serviço 4 s, ρ=0,8, chegadas constantes/exponenciais e bloqueios on/off.
São experiências didáticas adicionais; ρ<1 não garante filas pequenas numa execução finita com paragens.
A evidência anterior em `docs/auditoria-2026-12-15/cenarios_emparelhados.csv` provém do ensaio C#
fora do Editor, e não é importada como uma exportação Unity.
""")

code(r"""
additional = os.path.join(DATA, "additional_paired")
pairs = [("base", "no_block"), ("low_demand", "low_demand_no_block"),
         ("low_demand_frequent", "low_demand_no_block"),
         ("service4_constant", "service4_constant_no_block"),
         ("service4_exponential", "service4_exponential_no_block")]
paired_rows = []
for left, right in pairs:
    paths = [os.path.join(additional, name) for name in (left, right)]
    if not all(os.path.isfile(os.path.join(path, "batch.json")) for path in paths):
        print(f"Par ausente: {left} / {right}. Gerar os cenários adicionais no Unity (instruções acima).")
        continue
    a, b = [ba.load_batch(path, with_bags=False) for path in paths]
    for metric in ("mean_queue_wait_s", "mean_total_s", "end_time_s", "blocked_seconds"):
        result = ba.paired_difference(a.runs, b.runs, metric)
        paired_rows.append({"diferença (esquerda − direita)": left + " − " + right, "métrica": metric, **result})
if paired_rows:
    display(pd.DataFrame(paired_rows))
print("IC 95% t de Student para a média das diferenças por seed; intervalos individuais, sem correção de multiplicidade.")
""")

md(r"""
### Leitura dos testes e multiplicidade
O resultado histórico da Binomial **p=0,038** é preservado. A α=0,05 é um alerta isolado,
não prova de erro no gerador. Com vários testes, a probabilidade de pelo menos um falso alerta aumenta
(para m testes independentes, 1−(1−α)^m; aqui nem todos são independentes).
Não se escolhem seeds nem se aumenta N até o p-valor passar. As hipóteses, parâmetros e dados históricos
mantêm-se; resultados adicionais devem ser apresentados em separado.

## 11. Limitações
* Os parâmetros são **didáticos** (ver `docs/DATA_SOURCES.md`); a validação demonstra que a implementação segue as leis
  escolhidas, não que estas descrevem um aeroporto real.
* Amostras brutas dentro de cada execução vêm do mesmo stream SplitMix64; execuções diferentes usam seeds consecutivas.
  Os testes de ajustamento (KS, qui-quadrado) são indicativos; α não foi corrigido para comparações múltiplas.
* Tempos operacionais estão quantizados a Δt = 0,1 s; só as amostras brutas são comparadas às leis teóricas.
* Poisson: janelas limitadas a [0, 240 s) porque o horizonte comum mínimo das execuções (chegadas constantes) é ≥ 295 s.
  O tempo bloqueado (`blocked_seconds`) é contabilizado por tick pelo motor e difere ligeiramente da soma dos intervalos exatos.
* O comprimento da fila reconstrói-se dos eventos `ScanQueued`/`ScanStarted` (instantes de tick).
""")

nb = nbf.v4.new_notebook()
nb["cells"] = cells
nb["metadata"] = {"kernelspec": {"display_name": "Python 3", "language": "python", "name": "python3"},
                  "language_info": {"name": "python"}}
nbf.write(nb, os.path.join(HERE, "BAGFLOW_validation.ipynb"))
print("written", os.path.join(HERE, "BAGFLOW_validation.ipynb"))
