using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using OpenUtau.Api;
using OpenUtau.Classic;
using OpenUtau.Core.Ustx;

namespace OpenUtau.Plugin.Builtin {
    [Phonemizer("CON-NEX VCX English", "EN CON-NEX VCX", "CON-NEX Project", language: "EN")]
    public class ConnexVcxPhonemizer : SyllableBasedPhonemizer {

        private enum XConfigLevel {
            BaseOnly = 0,
            Basic = 1,
            Advanced = 2
        }

        private XConfigLevel activeXLevel = XConfigLevel.BaseOnly;
        private string activeSingerPath = string.Empty;

        private readonly Dictionary<string, UOto> xOtoMap = new Dictionary<string, UOto>(StringComparer.Ordinal);

        private readonly Dictionary<string, string> cmuToVcx = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase) {
            { "AA", "a" },  { "AE", "ae" }, { "AH", "ah" }, { "AO", "ao" },
            { "EH", "e" },  { "ER", "er" }, { "IH", "ih" }, { "IY", "i" },
            { "UH", "uh" }, { "UW", "u" },  { "AX", "ax" }, { "AXR", "axr" },
            { "EL", "el" }, { "EM", "em" }, { "EN", "en" }, { "IX", "ix" },
            { "AY", "ai" }, { "EY", "ei" }, { "OY", "oi" }, { "AW", "au" }, { "OW", "ou" },
            { "P", "p" },   { "B", "b" },   { "T", "t" },   { "D", "d" },
            { "K", "k" },   { "G", "g" },   { "F", "f" },   { "V", "v" },
            { "TH", "th" }, { "DH", "dh" }, { "S", "s" },   { "Z", "z" },
            { "SH", "sh" }, { "ZH", "zh" }, { "CH", "ch" }, { "JH", "jh" },
            { "M", "m" },   { "N", "n" },   { "L", "l" },   { "R", "r" },
            { "HH", "h" },  { "W", "w" },   { "Y", "y" },   { "NG", "ng" },
            { "DX", "dx" }, { "Q", "q" }
        };

        private readonly string[] vcxVowels = {
            "a", "ae", "ah", "ao", "e", "er", "ih", "i", "uh", "u",
            "ax", "axr", "el", "em", "en", "ix",
            "ai", "ei", "oi", "au", "ou"
        };

        private readonly string[] vcxConsonants = {
            "p", "b", "t", "d", "k", "g", "f", "v", "th", "dh",
            "s", "z", "sh", "zh", "ch", "jh", "m", "n", "l", "r",
            "h", "w", "y", "ng", "hy", "dx", "q"
        };

        private readonly HashSet<string> diphthongs = new HashSet<string> {
            "ai", "ei", "oi", "au", "ou"
        };

        private readonly HashSet<string> validVV = new HashSet<string> {
            "ai", "ei", "oi", "au", "ou", "ia", "ea", "ua",
            "aa_r", "ao_r", "air", "aur", "ia_hiatus", "ua_hiatus", "ei_hiatus", "ou_hiatus"
        };

        private readonly HashSet<string> validClusters = new HashSet<string> {
            "st", "sp", "sk", "pr", "tr", "kr", "bl", "kl", "fl",
            "br", "dr", "gr", "fr", "thr", "shr", "sw", "tw", "kw",
            "dw", "gw", "sf", "sm", "sn", "sl",
            "py", "by", "ky", "fy", "vy", "my", "ty", "dy", "ny", "ly",
            "str", "spr", "skr", "spl", "skw",
            "nd", "nt", "mp", "ngk", "ks", "kt", "pt", "ft", "st_end", "sp_end", "sk_end",
            "ld", "lt", "lp", "lk", "lf", "lm", "nth", "lth", "rth", "fth",
            "nz", "dz", "ts", "sps", "sks", "sts", "kst", "ngths"
        };

        protected override string[] GetVowels() => vcxVowels;
        protected override string[] GetConsonants() => vcxConsonants;
        protected override string GetDictionaryName() => "cmudict-0_7b.txt";

        public override void SetSinger(USinger singer) {
            base.SetSinger(singer);

            if (singer == null || string.IsNullOrEmpty(singer.Location)) {
                xOtoMap.Clear();
                activeXLevel = XConfigLevel.BaseOnly;
                activeSingerPath = string.Empty;
                return;
            }

            if (activeSingerPath == singer.Location && xOtoMap.Count > 0) {
                return;
            }

            xOtoMap.Clear();
            activeXLevel = XConfigLevel.BaseOnly;
            activeSingerPath = singer.Location;

            string advFile = LocateXFile(singer.Location, "xadvvcx.ini");
            string basicFile = LocateXFile(singer.Location, "xbasicvcx.ini");

            if (!string.IsNullOrEmpty(advFile)) {
                activeXLevel = XConfigLevel.Advanced;
                LoadXConfiguration(advFile, singer);
            } else if (!string.IsNullOrEmpty(basicFile)) {
                activeXLevel = XConfigLevel.Basic;
                LoadXConfiguration(basicFile, singer);
            }
        }

        private string LocateXFile(string rootPath, string fileName) {
            string direct = Path.Combine(rootPath, fileName);
            if (File.Exists(direct)) return direct;

            try {
                foreach (var dir in Directory.GetDirectories(rootPath)) {
                    string sub = Path.Combine(dir, fileName);
                    if (File.Exists(sub)) return sub;
                }
            } catch {
            }
            return string.Empty;
        }

        private void LoadXConfiguration(string iniPath, USinger singer) {
            string baseDir = Path.GetDirectoryName(iniPath) ?? singer.Location;
            var otoSet = new UOtoSet(new OtoSet { File = iniPath }, baseDir);
            var subbanks = singer.Subbanks?.ToArray() ?? Array.Empty<USubbank>();

            foreach (var raw in File.ReadAllLines(iniPath)) {
                string line = raw.Trim();
                if (string.IsNullOrEmpty(line) || line.StartsWith("#") || line.StartsWith(";") || !line.Contains("=")) {
                    continue;
                }

                int eqIndex = line.IndexOf('=');
                string wavFile = line.Substring(0, eqIndex).Trim();
                string[] parts = line.Substring(eqIndex + 1).Split(',');
                if (parts.Length < 6) continue;

                string alias = parts[0].Trim();
                if (double.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out double offset) &&
                    double.TryParse(parts[2], NumberStyles.Float, CultureInfo.InvariantCulture, out double consonant) &&
                    double.TryParse(parts[3], NumberStyles.Float, CultureInfo.InvariantCulture, out double cutoff) &&
                    double.TryParse(parts[4], NumberStyles.Float, CultureInfo.InvariantCulture, out double preutter) &&
                    double.TryParse(parts[5], NumberStyles.Float, CultureInfo.InvariantCulture, out double overlap)) {

                    var rawOto = new Oto {
                        Alias = alias,
                        Wav = wavFile,
                        Offset = offset,
                        Consonant = consonant,
                        Cutoff = cutoff,
                        Preutter = preutter,
                        Overlap = overlap
                    };

                    var oto = UOto.OfDummy(alias);
                    try {
                        oto = new UOto(rawOto, otoSet, subbanks);
                    } catch {
                    }

                    xOtoMap[alias] = oto;

                    try {
                        if (singer.Otos != null && !singer.Otos.Any(o => o.Alias == alias)) {
                            singer.Otos.Add(oto);
                        }
                    } catch {
                    }
                }
            }
        }

        protected override string[] GetSymbols(Note note) {
            var rawSymbols = base.GetSymbols(note);
            if (rawSymbols == null || rawSymbols.Length == 0) {
                return rawSymbols;
            }

            var mapped = new List<string>(rawSymbols.Length);
            foreach (var sym in rawSymbols) {
                string clean = new string(sym.Where(c => !char.IsDigit(c)).ToArray());
                if (cmuToVcx.TryGetValue(clean, out string vcx)) {
                    mapped.Add(vcx);
                } else {
                    mapped.Add(clean.ToLowerInvariant());
                }
            }
            return mapped.ToArray();
        }

        protected override List<string> ProcessSyllable(Syllable syllable) {
            var result = new List<string>();
            string prevV = syllable.prevV;
            var cc = syllable.cc;
            string v = syllable.v;

            bool isDiphthong = diphthongs.Contains(v);
            string headVowel = isDiphthong ? GetDiphthongHead(v) : v;

            if (cc.Length == 0) {
                if (!string.IsNullOrEmpty(prevV)) {
                    string prevTail = diphthongs.Contains(prevV) ? GetDiphthongTail(prevV) : prevV;
                    string vvKey = $"{prevTail}{headVowel}";

                    if (activeXLevel == XConfigLevel.Advanced && HasX($"x_{vvKey}_fused")) {
                        result.Add($"x_{vvKey}_fused");
                    } else if (activeXLevel >= XConfigLevel.Basic && HasX($"x_{vvKey}_bridge")) {
                        result.Add($"x_{vvKey}_bridge");
                    } else if (validVV.Contains(vvKey) && HasBase(vvKey)) {
                        result.Add(vvKey);
                    } else {
                        result.Add(headVowel);
                    }
                } else {
                    result.Add(headVowel);
                }
            } else if (cc.Length == 1) {
                string c = cc[0];
                string cv = $"{c}{headVowel}";

                if (!string.IsNullOrEmpty(prevV)) {
                    string prevTail = diphthongs.Contains(prevV) ? GetDiphthongTail(prevV) : prevV;
                    string vc = $"{prevTail}{c}";
                    string vcvFused = $"x_{prevTail}{c}{headVowel}";

                    if (activeXLevel == XConfigLevel.Advanced && HasX(vcvFused)) {
                        result.Add(vcvFused);
                    } else {
                        if (HasBase(vc)) result.Add(vc);
                        result.Add(HasBase(cv) ? cv : headVowel);
                    }
                } else {
                    result.Add(HasBase(cv) ? cv : headVowel);
                }
            } else {
                string cluster = string.Join("", cc);
                string lastC = cc.Last();
                string lastCv = $"{lastC}{headVowel}";

                if (cc.Length == 2 && cc[0] == cc[1]) {
                    string gem = $"{cc[0]}{cc[1]}";
                    if (activeXLevel == XConfigLevel.Advanced && HasX($"x_{gem}_fused")) {
                        result.Add($"x_{gem}_fused");
                        result.Add(lastCv);
                    } else if (activeXLevel >= XConfigLevel.Basic && HasX($"x_{gem}_{lastCv}")) {
                        result.Add($"x_{gem}_{lastCv}");
                    } else {
                        if (HasBase(gem)) result.Add(gem);
                        result.Add(lastCv);
                    }
                } else if (cc.Length == 3 && activeXLevel == XConfigLevel.Advanced) {
                    string breath = $"x_{cc[0]}{cc[1]} {cc[2]}_breath";
                    if (HasX(breath)) {
                        result.Add(breath);
                        result.Add(lastCv);
                    } else if (validClusters.Contains(cluster) && HasBase(cluster)) {
                        result.Add(cluster);
                        result.Add(lastCv);
                    } else {
                        AppendClusterFallback(prevV, cc, headVowel, result);
                    }
                } else if (validClusters.Contains(cluster) && HasBase(cluster)) {
                    if (!string.IsNullOrEmpty(prevV)) {
                        string prevTail = diphthongs.Contains(prevV) ? GetDiphthongTail(prevV) : prevV;
                        if (HasBase($"{prevTail}{cc[0]}")) {
                            result.Add($"{prevTail}{cc[0]}");
                        }
                    }
                    result.Add(cluster);
                    result.Add(lastCv);
                } else {
                    AppendClusterFallback(prevV, cc, headVowel, result);
                }
            }

            if (isDiphthong) {
                if (activeXLevel == XConfigLevel.Advanced && HasX($"x_{v}_fused")) {
                    result.Add($"x_{v}_fused");
                } else if (activeXLevel >= XConfigLevel.Basic && HasX($"x_{v}_bridge")) {
                    result.Add($"x_{v}_bridge");
                } else if (HasBase(v)) {
                    result.Add(v);
                }
            }

            if (activeXLevel >= XConfigLevel.Basic && result.Count >= 2) {
                string p1 = result[result.Count - 2];
                string p2 = result[result.Count - 1];
                string mirrored = $"{p1} {p2}";
                if (HasX(mirrored)) {
                    result.RemoveRange(result.Count - 2, 2);
                    result.Add(mirrored);
                }
            }

            return result;
        }

        protected override List<string> ProcessEnding(Ending ending) {
            var result = new List<string>();
            string prevV = ending.prevV;
            var cc = ending.cc;

            if (cc.Length == 0) {
                return result;
            }

            string tailVowel = diphthongs.Contains(prevV) ? GetDiphthongTail(prevV) : prevV;

            if (cc.Length == 1) {
                string vc = $"{tailVowel}{cc[0]}";
                if (HasBase(vc)) {
                    result.Add(vc);
                }
            } else {
                string cluster = string.Join("", cc);
                string firstVc = $"{tailVowel}{cc[0]}";
                if (HasBase(firstVc)) {
                    result.Add(firstVc);
                }
                if (validClusters.Contains(cluster) && HasBase(cluster)) {
                    result.Add(cluster);
                }
            }

            return result;
        }

        private string GetDiphthongHead(string diph) => diph switch {
            "ai" => "a",
            "ei" => "e",
            "oi" => "ao",
            "au" => "a",
            "ou" => "o",
            _ => "a"
        };

        private string GetDiphthongTail(string diph) => diph switch {
            "ai" => "ih",
            "ei" => "ih",
            "oi" => "ih",
            "au" => "uh",
            "ou" => "uh",
            _ => "ih"
        };

        private void AppendClusterFallback(string prevV, string[] cc, string v, List<string> result) {
            if (!string.IsNullOrEmpty(prevV)) {
                string prevTail = diphthongs.Contains(prevV) ? GetDiphthongTail(prevV) : prevV;
                string firstVc = $"{prevTail}{cc[0]}";
                if (HasBase(firstVc)) result.Add(firstVc);
            }
            string lastCv = $"{cc.Last()}{v}";
            result.Add(HasBase(lastCv) ? lastCv : v);
        }

        private bool HasBase(string alias) => singer != null && singer.TryGetMappedOto(alias, 0, out _);
        private bool HasX(string alias) => xOtoMap.ContainsKey(alias) || HasBase(alias);
    }
}
