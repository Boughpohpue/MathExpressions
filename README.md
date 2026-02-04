# Infertus.Math.Expressions — Symbolic Math & Fraction Evaluator

A small but powerful **symbolic math engine** written in C#, focused on:

* parsing mathematical expressions
* respecting operator precedence
* evaluating expressions step by step
* working with **fractions symbolically**, not just numerically
* explaining *how* a result was calculated

This project started as a nostalgic experiment inspired by a university parser from ~25 years ago — and grew into a fully structured expression and fraction evaluator built **from scratch in one day**.

---

## Features

### ✔ Expression parsing

* Supports `+ - * / ^`
* Handles parentheses and nesting
* Proper operator precedence
* Unary negation (`-3`, `(-5+2)`)

### ✔ Symbolic evaluation

* Expressions are represented as **trees**, not strings
* No fake string substitution
* No early floating-point evaluation
* Everything is compiled, simplified, and recompiled structurally

### ✔ Fraction support

* Fractions are first-class citizens
* Nested fraction expressions
* Automatic simplification using GCD
* Exact rational results (no floating-point artifacts)

### ✔ Step-by-step explanation

* Every meaningful transformation is logged
* Ideal for learning, debugging, or just enjoying math

---

## Example: Expression evaluation

**Input expression:**

```
Input expression:
(6+9)+(-3+4)*(5+6)-(7+8)/(9-4)
```

**Output:**

```
Calculations:
((6+9)+(-3+4)*(5+6)-(7+8)/(9-4))
((6+9)+((-3+4)*(5+6))-(7+8)/(9-4))
((6+9)+((-3+4)*(5+6))-((7+8)/(9-4)))
(6+9) = 15
((-3+4)*(5+6))
(-3+4) = 1
(5+6) = 11
((-3+4)*(5+6)) = (1*11) = 11
((7+8)/(9-4))
(7+8) = 15
(9-4) = 5
((7+8)/(9-4)) = (15/5) = 3
(6+9)+(-3+4)*(5+6)-(7+8)/(9-4) = (15+1*11-15/5) = 23

RESULT: 23
==========
```

---

## Example: Fraction evaluation with explanation

**Input:**

```
Nested fraction operation expression:
((1/2) + (1/3)) / ((2/5) * (3/4))

```

**Calculations:**

```
Calculations:
((1/2) + (1/3)) / ((2/5) * (3/4))
(1/2)
(1/3)
((1/2)+(1/3))
(1*3) = 3
(1*2) = 2
(2*3) = 6
((3+2)/6)
((1/2)+(1/3)) = ((1*3)+(1*2))/(2*3)
(2/5)
(3/4)
((2/5)*(3/4))
(6/20)
(6/20) = 3/10
((2/5)*(3/4)) = 3/10
((1/2) + (1/3)) / ((2/5) * (3/4))
((1*3)+(1*2))
((1*3)+(1*2)) = (3+2) = 5
(50/18)
(50/18) = 25/9
((1/2) + (1/3)) / ((2/5) * (3/4)) = 25/9

RESULT: 25/9
============
```

---

## Design philosophy

* **Structure over strings**
  Expressions and fractions are real objects, not text hacks.

* **Symbolic first, numeric last**
  Evaluation happens only when it *should*.

* **Readable math output**
  Logs are designed to look like how a human would solve it on paper.

* **No dependencies, no shortcuts**
  Everything implemented manually for clarity and control.

---

## Possible next steps

* symbolic variables (`x`, `y`)
* rational powers
* configurable verbosity levels
* pretty-print formatting
* equation solving

---

## Why this exists

Because sometimes the best way to relax is to:

* build something clean
* make it correct
* and understand *every line of it*

This project is for curiosity, craftsmanship, and fun.

---
