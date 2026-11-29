# MLExampleSpellChecker

## 2. Spellchecker

### 2a. Setup

* **Vocab:** `"abct_"`
* **Dictionary (One-Hot Encoding):**

```text
"a": [ 1, 0, 0, 0, 0 ]
"b": [ 0, 1, 0, 0, 0 ]
"c": [ 0, 0, 1, 0, 0 ]
"t": [ 0, 0, 0, 1, 0 ]
"_": [ 0, 0, 0, 0, 1 ]
```

---

### 2b. Training

* **Data:** `["c_t", "b_t", "c_b", ...]`
* **Data (One-Hot):**

```text
[ 0,0,1,0,0,  0,0,0,0,1,  0,0,0,1,0 ]  // "c_t"
[ 0,1,0,0,0,  0,0,0,0,1,  0,0,0,1,0 ]  // "b_t"
[ 0,0,1,0,0,  0,0,0,0,1,  0,1,0,0,0 ]  // "c_b"
...
```

* **Targets:** `["cat", "bat", "cab", ...]`
* **Targets (One-Hot):**

```text
[ 0,0,1,0,0,  1,0,0,0,0,  0,0,0,1,0 ]  // "cat"
[ 0,1,0,0,0,  1,0,0,0,0,  0,0,0,1,0 ]  // "bat"
[ 0,0,1,0,0,  1,0,0,0,0,  0,1,0,0,0 ]  // "cab"
...
```

* **Weights (15 rows) & Biases:**

```text
[ 2.5, -1.2, 0.1, 1.3, -0.5, -0.3, 0.1, 0.2, -0.8, 0.4, 0.5, -0.6, 2.7, -3.8, 0.9 ]  Bias: 5.2
[ 1.5, -2.2, 0.2, 3.3, -0.8, -0.3, 0.2, 0.1, -0.3, 0.6, 0.5, -0.8, 4.7, -1.8, 0.8 ]  Bias: 3.1
[ 2.3, -1.5, 0.3, 3.1, -0.5, -0.3, 0.8, 0.1, -0.2, 0.4, 0.5, -0.6, 2.7, -1.4, 0.9 ]  Bias: 1.6
...
```

---

### 2c. Prediction / Inference

* **Input:** `"c_t"`
* **Input (Normalized / One-Hot):**

```text
[ 0,0,1,0,0,  0,0,0,0,1,  0,0,0,1,0 ]  // "c_t"
```

* **Predict (15 rows — 3 character slots × 5 vocab letters):**

```text
Sigmoid(w1*i1 + w2*i2 + w3*i3 + ... + w15*i15 + b)  // 1a (1st slot - letter 'a')
Sigmoid(w1*i1 + w2*i2 + w3*i3 + ... + w15*i15 + b)  // 1b
Sigmoid(w1*i1 + w2*i2 + w3*i3 + ... + w15*i15 + b)  // 1c
Sigmoid(w1*i1 + w2*i2 + w3*i3 + ... + w15*i15 + b)  // 1t
Sigmoid(w1*i1 + w2*i2 + w3*i3 + ... + w15*i15 + b)  // 1_
Sigmoid(w1*i1 + w2*i2 + w3*i3 + ... + w15*i15 + b)  // 2a (2nd slot - letter 'a')
...
```

* **Output:** `"cat"` *(take the highest probability for each 5-element chunk)*

```text
Scores (15): [ 0.01, 0.02, 0.96, 0.01, 0.01,   0.95, 0.03, 0.01, 0.02, 0.01,   0.01, 0.02, 0.01, 0.97, 0.01 ]
One-Hot:     [ 0,0,1,0,0,  1,0,0,0,0,  0,0,0,1,0 ]  // "cat"
Decoded:     "cat"
```
