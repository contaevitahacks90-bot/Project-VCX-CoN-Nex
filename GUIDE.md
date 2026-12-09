# CoN-NeX VCX — Official Complete Guide

> **⚠️ BETA NOTICE:** This project is currently in **BETA**. Please report any errors in the guide, reclist, `oto.ini` templates, or phonemizer via GitHub Issues. You can support the project by creating VCX voicebanks and showcasing them!

---

## Table of Contents
1. [Introduction & Premise](#1-introduction--premise)
2. [Comparison with Other English UTAU Systems](#2-comparison-with-other-english-utau-systems)
3. [Official How-to-Make a VCX Voicebank (Recording Guide)](#3-official-how-to-make-a-vcx-voicebank-recording-guide)
4. [How to Set CC, CCC, and VV in the `oto.ini` File](#4-how-to-set-cc-ccc-and-vv-in-the-otoini-file)
5. [How to Use the `X` to Connect Phonemes More Smoothly](#5-how-to-use-the-x-to-connect-phonemes-more-smoothly)
6. [How Does the Phonemizer Work?](#6-how-does-the-phonemizer-work)
7. [Official Phonemizer Guide (For Coders)](#7-official-phonemizer-guide-for-coders)
8. [English Phoneme Inventory Reference](#8-english-phoneme-inventory-reference)
9. [Downloads & File Structure](#9-downloads--file-structure)

---

## 1. Introduction & Premise

**CoN-NeX VCX** is a continuous, mirror-based English voicebank standard built for **OpenUtau** (and adaptable to classic UTAU).

Traditional English voicebank formats either sacrifice natural coarticulation (like **C+V**) or demand massive, exhausting recording lists and thousands of `oto.ini` entries (like **VCCV** and full **ARPAsing**). CoN-NeX VCX solves this with three core design rules:

1. **100% Continuous Mirrored Recording (No Isolated Consonants):** Every single line in the reclist is recorded continuously without internal pauses. Instead of recording isolated consonants (`C`) or separate `VC` files, you record mirrored chains (`CVVC` like `paap_peep_piip` and `VCCV` like `ello_anna`) at **120 BPM (6–12 beats per line)** and extract both directions (`CV` and `VC`, plus `VV` and `CC`) from the same natural breath.
2. **`VC + CV` Word Boundaries:** Transitions between two different words are handled cleanly by joining the final `VC` of the first word with the initial `CV` of the next—eliminating over 1,000 unnecessary cross-word `CC` entries.
3. **Modular `X` Operator:** The **`X`** acts as a smart phoneme linker and caller. You can ship a lightweight voicebank using only the base `oto.ini`, or drop optional `xbasicvcx.ini` / `xadvvcx.ini` files into the folder for locked transitions and studio-grade smoothness.

---

## 2. Comparison with Other English UTAU Systems

Assuming every voicebank is recorded and configured cleanly within its own rules:

| System | Recording Size | `oto.ini` Size | Smoothness & Realism | Best Use Case |
| :--- | :--- | :--- | :--- | :--- |
| **C+V** | ~40–60 lines | Minimal | Low (robotic/choppy) | Quick prototypes |
| **CVVC English** | ~150–250 lines | Low–Medium | Medium | Lightweight voicebanks |
| **ARPAsing** | ~300–580 lines | ~2,500–3,000 lines | High | Plug-and-play compatibility |
| **CoN-NeX VCX** | **141 continuous lines** | **683 base** *(+276 Basic X / +729 Adv X)* | **Very High** | Best balance of speed, low fatigue, and natural coarticulation |
| **CZ VCCV** | ~1,066+ lines | ~3,400+ lines | Maximum | Extreme acoustic realism without time limits |

---

## 3. Official How-to-Make a VCX Voicebank (Recording Guide)

### Step 1: Environment Setup
* **Software:** Open **OREMO** or **vLabeler**.
* **Files Needed:** Load `reclistvcx.txt` as your recording list and `commentsvcx.txt` as your pronunciation guide.
* **Tempo & Breath:** Set your metronome/BGM to **120 BPM** (`500 ms` per beat). Each line is designed to fit comfortably within **6 to 12 beats** (default **8 beats = 4,000 ms**).

### Step 2: The Golden Recording Rules
* **Rule 1 — Never Stop Between Units:** Record each line in one continuous, steady airflow from start to finish. Do not breathe or pause at the `_` underscores.
* **Rule 2 — Why Underscores (`_`) Exist:** Underscores separate mirrored blocks visually (`paap_peep_piip`) so you articulate each block cleanly without accidentally creating double consonants (`pp`) between blocks.
* **Rule 3 — Follow `commentsvcx.txt`:** Two-letter vowel codes like `ae` (*cAt*), `ih` (*shIp*), `uh` (*bOOk*), and `axr` (*bettER*) represent single monophthong vowels, not diphthongs. Always read the English reference word in the comment window.
* **Rule 4 — Keep Pitch & Volume Flat:** Maintain consistent vocal projection across the entire 8-beat phrase so inverted `VC` endings don't sound quieter than `CV` beginnings.

---

## 4. How to Set `CC`, `CCC`, and `VV` in the `oto.ini` File

Your base `oto.ini` (built from `basevcxoto.ini`) must contain **only pure base units** (`V`, `CV`, `VC`, `VV`, geminate `CC`, and syllabic `CC`/`CCC` clusters). **Never mix `X` bridges into the base `oto.ini`.**

At **120 BPM**, each beat equals **`500 ms`**:
* **Beat 0 (`0–500 ms`):** Silence / breath preparation.
* **Beats 1–6 (`500–3500 ms`):** Active syllables (1 unit per beat).
* **Beat 7 (`3500–4000 ms`):** Clean release tail.

### A. Setting `VV` (Diphthongs, R-Colored Vowels & Hiatuses)
Extracted from `CVVC` matrices (e.g., `haik_beik_boit`, `saar_paor_fair_haur`):
* **Offset (Left Blue):** Place just after the initial consonant finishes releasing into the first vowel.
* **Overlap (Green):** `120–150 ms` to blend smoothly with the preceding `CV`.
* **Preutterance (Red):** Place right at the start of the vowel-to-vowel glide movement (`160–200 ms`).
* **Consonant / Fix (Pink):** Cover the **entire timbre glide** between the first and second vowel (`280–340 ms`). Leave only the stable tail of the second vowel in the white stretchable zone so long notes don't stretch the diphthong in slow motion.
* **Cutoff (Right Blue):** End before the closing consonant starts.

### B. Setting Geminate `CC` (Double Consonants Inside Words)
Extracted from mirrored `VCCV` matrices (e.g., `ello_anna`, `happi_abbi`):
* **Offset (Left Blue):** Start right where the first vowel closes into the doubled consonant.
* **Preutterance (Red):** Place directly at the center/articulation point of the **second** consonant (`60–80 ms`).
* **Overlap (Green):** Half of Preutterance (`30–40 ms`) for liquids/nasals (`ll`, `nn`, `mm`, `rr`) to avoid volume dips or flanging; shorter (`15–25 ms`) for stops (`pp`, `tt`, `kk`).
* **Consonant / Fix (Pink):** Cover the full consonantal hold until the following vowel opens (`110–140 ms`).

### C. Setting `CC` and `CCC` Clusters (Syllable Onsets & Codas)
Extracted from continuous cluster lines (e.g., `sta_spi_skai`, `stri_spri_skri`, `and_ant_amp_angk`):
* **Offset (Left Blue):** Start right at the very beginning of the first consonant (`s` in `str`).
* **Preutterance (Red):** Place at the release point of the **last consonant** right as the vowel begins (`75–85 ms` for `CC`; `95–110 ms` for `CCC`). This forces the cluster (`s-t-r`) to play slightly ahead of the beat so the vowel lands on time.
* **Overlap (Green):** Short (`20–30 ms`) so voiceless fricatives (`s`, `f`, `th`) don't blur.
* **Consonant / Fix (Pink):** Cover the entire cluster up to the stable vowel core (`130–160 ms`).

---

## 5. How to Use the `X` to Connect Phonemes More Smoothly

The **`X` Configuration** is modular and stored in separate files (`xbasicvcx.ini` or `xadvvcx.ini`) inside the voicebank folder alongside `oto.ini`.

### Level 1: Basic `X` Configuration (`xbasicvcx.ini`)
Solves ~90% of crossfade glitches by locking anchor bridges between adjacent units:
1. **`CV VC` Bridges (in `CVVC`):**
   * Set **Offset** at the start of the `CV`.
   * Lock **Preutterance (Red)** dead-center at the `V-V` / beat turn (`500 ms` from Offset).
   * Extend **Fix (Pink)** past the vowel transition into the closing consonant (`620 ms`).
   * End **Cutoff** right after the closing consonant releases.
2. **`VC CV` Bridges (in `VCCV`):**
   * Lock **Preutterance (Red)** directly on the boundary between the closing `VC` and opening `CV`.
   * Extend **Fix (Pink)** through the end of the `VC` transition so the resampler doesn't stretch the consonant cluster.
3. **`VV` Bridges:** Pre-aligned glide anchors (`x_ai_bridge`, `x_au_bridge`) for fast diphthongs.

### Level 2: Advanced `X` Configuration (`xadvvcx.ini`)
Eliminates virtually all synthetic seams for commercial-grade vocal flow:
1. **Fused `VV` (`AA`-Style Continuity):** Long overlap (`240–250 ms`) and extended fix (`380 ms`) across continuous vowels (`x_aaaa`, `x_iyiy`) and glides (`x_ay_fused`).
2. **`V + CV` Continuous Linking (`VCV` / `CVC` Flow):** Bridges consecutive blocks inside mirrored chains (e.g., `x_aapae` inside `paap_paep_pahp`) so multi-syllable words flow like Japanese VCV.
3. **Fused Geminates & `CC C` Final-Consonant Breath:** Extends `CC` holds (`x_ll_fused`) and adds controlled release space on triple clusters (`x_st r_breath`, `x_sp r_breath`, `x_sk r_breath`) so final consonants never clip.

---

## 6. How Does the Phonemizer Work?

When you type English lyrics into OpenUtau notes using **`EN CON-NEX VCX`**, the phonemizer executes a 4-stage pipeline in real time:

1. **Runtime `X` Detection (`SetSinger`):** Scans the active voicebank folder (including subbanks) for `xadvvcx.ini` or `xbasicvcx.ini`. If found, it parses and injects those `UOto` entries directly into OpenUtau's runtime singer table without touching your base `oto.ini`.
2. **CMU Dictionary Lookup & Normalization:** Queries OpenUtau's built-in English dictionary (`cmudict-0_7b.txt`), strips stress numbers (`AA1` → `AA`), and translates ARPAbet symbols into CoN-NeX VCX notation (`a`, `ae`, `ax`, `dx`, `q`, etc.).
3. **Syllable & Diphthong Decomposition:**
   * Splits syllables into **`CV` + (`VV`) + `VC`**.
   * Expands diphthongs automatically (e.g., `time` → `t` + `ai` + `m` → `ta` + `ai` + `im`).
   * Preserves geminates (`Connect` → `kax` + `axn` + `nn` + `ne` + `ek` + `kt`) and syllabic clusters (`string` → `str` + `ihng`).
   * Uses clean **`VC + CV`** transitions across word boundaries.
4. **Smart Fallback Cascade:**
   * **If Advanced `X` is loaded:** Calls `x_..._fused`, `VCV` links, and `_breath` clusters first.
   * **If Basic `X` is loaded:** Calls `CV VC` / `VC CV` bridges where configured and resolves remaining `VV`/`CC` joins natively.
   * **If Base Only:** Builds everything cleanly from `basevcxoto.ini` (`oto.ini`).

---

## 7. Official Phonemizer Guide (For Coders)

If you want to contribute to `ConnexVcxPhonemizer.cs` or build custom extensions:

### Architecture Overview
* **Base Class:** Inherits from `OpenUtau.Plugin.Builtin.SyllableBasedPhonemizer`.
* **Target Framework:** `.NET 10.0` (or matching your local `OpenUtau.Core.dll` runtime version).
* **Core Dependencies:** `OpenUtau.Core.dll` and `OpenUtau.Plugin.Builtin.dll`.

### Key Methods to Maintain
* `SetSinger(USinger singer)`: Detects `xadvvcx.ini` (`XLevel.Advanced`) or `xbasicvcx.ini` (`XLevel.Basic`) via `File.Exists` and calls `TryInjectIntoSingerOtos()`.
* `TryInjectIntoSingerOtos()`: Parses standard `file.wav=alias,offset,consonant,cutoff,preutter,overlap` lines into `OpenUtau.Classic.Oto` structs, wraps them in `UOto(rawOto, otoSet, subbanks)`, and registers them in `singer.Otos`.
* `GetSymbols(Note note)`: Handles dictionary lookup via `GetBaseDic()` and maps ARPAbet phones via `ArpaToVcxMap`.
* `ProcessSyllable(Syllable syllable)` & `ProcessEnding(Ending ending)`: Controls alias priority routing (`HasAlias(alias)` checks before falling back to base units).

### How to Build from Source
```bash
dotnet build ConnexVcxPhonemizer.csproj -c Release
```
Copy `bin/Release/net10.0/ConnexVcxPhonemizer.dll` into `OpenUtau/Plugins/` and restart OpenUtau.

---

## 8. English Phoneme Inventory Reference

* **16 Vowels & Syllabics (`V`):** `a` (*fAther*), `ae` (*cAt*), `ah` (*cUp*), `ao` (*thOUght*), `e` (*bEd*), `er` (*bIRd*), `ih` (*shIp*), `i` (*shEEp*), `uh` (*bOOk*), `u` (*fOOl*), `ax` (*About*), `axr` (*bettER*), `ix` (*rosEs*), `el` (*bottLE*), `em` (*rhythM*), `en` (*buttON*).
* **27 Consonants & Allophones:** `p, b, t, d, k, g, f, v, th, dh, s, z, sh, zh, ch, jh, m, n, l, r` + positional `h, w, y, ng, hy` (*HUge*), `dx` (*waTer*), `q` (*buTTon*).
* **Diphthongs, R-Vowels & Hiatuses (`VV`):** `ai, ei, oi, au, ou, ia, ea, ua, aar, aor, air, aur, i_a, u_a, ei_i, ou_a`.
* **20 Geminates (`CC`):** `pp, bb, tt, dd, kk, gg, ff, vv, thth, dhdh, ss, zz, shsh, zhzh, chch, jhjh, mm, nn, ll, rr`.
* **Onset & Coda Clusters (`CC` / `CCC`):** `st, sp, sk, pr, tr, kr, bl, kl, fl, br, dr, gr, fr, thr, shr, sw, tw, kw, dw, gw, sf, sm, sn, sl, py, by, ky, fy, vy, my, ty, dy, ny, ly, str, spr, skr, spl, skw` + codas `nd, nt, mp, ngk, ks, kt, pt, ft, st_end, sp_end, sk_end, ld, lt, lp, lk, lf, lm, nth, lth, rth, fth, nz, dz, ts, sps, asks, asts, akst, ngths`.

---

## 9. Downloads & File Structure

When downloading or setting up a **CoN-NeX VCX** package, use the following official filenames:

* `manualvcx.txt` — Complete theoretical and technical manual
* `reclistvcx.txt` — Official 141-line continuous recording list (120 BPM)
* `commentsvcx.txt` — Pronunciation guide for OREMO / vLabeler
* `basevcxoto.ini` — Required base configuration *(rename to `oto.ini` inside your voicebank folder)*
* `xbasicvcx.ini` — Optional Basic X configuration file
* `xadvvcx.ini` — Optional Advanced X configuration file
* `ConnexVcxPhonemizer.dll` — Compiled OpenUtau phonemizer plugin *(place inside `OpenUtau/Plugins/`)*
* `ConnexVcxPhonemizer.cs` — Open-source C# phonemizer code
* `ConnexVcxPhonemizer.csproj` — .NET build project file
* `criar_banco_X.py` — Optional Python script to generate the synthetic generic test voicebank `"X"`
