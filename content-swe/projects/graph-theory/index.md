---
title: Graph theory connectivity testing
slug: graph-theory
tagline: Graph algorithms with NetworkX for a university course.
roles:
  - Developer
team: solo
engine: Python and NetworkX
context: University course, Shahid Beheshti University
type: solo
size: mini
year: 2023
order: 3
tags:
  - Python
  - NetworkX
links:
  - label: "GitHub"
    url: https://github.com/TrystVar/Graph-theory-final-project
    kind: github
---

Final project for a graph theory course. The project uses Python, NetworkX, NumPy, pandas and Matplotlib to explore connectivity in graphs. It checks how often Erdős–Rényi random graphs are optimally connected, meaning node connectivity (κ) equals edge connectivity (λ) equals minimum degree (δ). It does this with Monte Carlo simulations of 500 graphs per size, for sizes 7 to 50. It also compares structured families (prisms, antiprisms, hypercubes/Hamming graphs, circulant ring graphs and Platonic solids). It measures network robustness through random node removal, max-flow/min-cut and average path length. Multilayer networks are built from separate graphs linked by probabilistic inter-layer edges, and rendered as layered 3D plots.

## What I learned
- Monte Carlo simulation of how often random graphs satisfy κ = λ = δ as graph size grows, with a regression plot of the trend.

- Graph analysis helpers: node and edge connectivity, minimum degree, diameter, greedy coloring, and max-flow / Stoer–Wagner min-cut.

- Constructors for prisms, antiprisms, hypercubes, Hamming graphs and circulant ring graphs.

- Robustness experiments: remove a random fraction of nodes and measure the percentage change in a connectivity-based metric.

- Multilayer graph builder and a 3D layered visualization (LayeredNetworkGraph)