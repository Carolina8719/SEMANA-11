using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

class Translator
{
    // Diccionario bidireccional: inglés -> español y español -> inglés
    static Dictionary<string, string> enToEs = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        { "time",       "tiempo"    },
        { "person",     "persona"   },
        { "year",       "año"       },
        { "way",        "camino"    },
        { "day",        "día"       },
        { "thing",      "cosa"      },
        { "man",        "hombre"    },
        { "world",      "mundo"     },
        { "life",       "vida"      },
        { "hand",       "mano"      },
        { "part",       "parte"     },
        { "child",      "niño"      },
        { "eye",        "ojo"       },
        { "woman",      "mujer"     },
        { "place",      "lugar"     },
        { "work",       "trabajo"   },
        { "week",       "semana"    },
        { "case",       "caso"      },
        { "point",      "punto"     },
        { "government", "gobierno"  },
        { "company",    "empresa"   }
    };

    static Dictionary<string, string> esToEn = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        { "tiempo",   "time"       },
        { "persona",  "person"     },
        { "año",      "year"       },
        { "camino",   "way"        },
        { "día",      "day"        },
        { "cosa",     "thing"      },
        { "hombre",   "man"        },
        { "mundo",    "world"      },
        { "vida",     "life"       },
        { "mano",     "hand"       },
        { "parte",    "part"       },
        { "niño",     "child"      },
        { "ojo",      "eye"        },
        { "mujer",    "woman"      },
        { "lugar",    "place"      },
        { "trabajo",  "work"       },
        { "semana",   "week"       },
        { "caso",     "case"       },
        { "punto",    "point"      },
        { "gobierno", "government" },
        { "empresa",  "company"    }
    };

    // ---------------------------------------------------------------
    // Traduce una frase conservando puntuación y mayúsculas originales
    // ---------------------------------------------------------------
    static string TranslatePhrase(string phrase, Dictionary<string, string> dict)
    {
        // Separamos la frase en tokens: palabras y separadores (puntuación, espacios)
        string[] tokens = Regex.Split(phrase, @"(\W+)");
        StringBuilder result = new StringBuilder();

        foreach (string token in tokens)
        {
            if (dict.TryGetValue(token, out string translation))
            {
                // Preservar mayúscula inicial si la tenía el original
                if (char.IsUpper(token[0]))
                    translation = char.ToUpper(translation[0]) + translation.Substring(1);

                result.Append(translation);
            }
            else
            {
                result.Append(token);
            }
        }
        return result.ToString();
    }

    // ---------------------------------------------------------------
    // Opción 1 — Traducir una frase
    // ---------------------------------------------------------------
    static void OptionTranslate()
    {
        Console.WriteLine("\n  ¿En qué dirección desea traducir?");
        Console.WriteLine("  [1] Español  →  Inglés");
        Console.WriteLine("  [2] Inglés   →  Español");
        Console.Write("  Seleccione: ");
        string dir = Console.ReadLine()?.Trim();

        Dictionary<string, string> selectedDict;
        string langFrom, langTo;

        if (dir == "1")
        {
            selectedDict = esToEn;
            langFrom = "Español"; langTo = "Inglés";
        }
        else if (dir == "2")
        {
            selectedDict = enToEs;
            langFrom = "Inglés"; langTo = "Español";
        }
        else
        {
            Console.WriteLine("\n  [!] Opción no válida.");
            return;
        }

        Console.Write($"\n  Ingrese la frase en {langFrom}: ");
        string input = Console.ReadLine() ?? "";

        if (string.IsNullOrWhiteSpace(input))
        {
            Console.WriteLine("\n  [!] No ingresó ninguna frase.");
            return;
        }

        string translated = TranslatePhrase(input, selectedDict);

        Console.WriteLine($"\n  ┌─ Original   ({langFrom}): {input}");
        Console.WriteLine($"  └─ Traducción ({langTo}):  {translated}");
        Console.WriteLine("  (Las palabras no registradas se conservan sin cambio)");
    }

    // ---------------------------------------------------------------
    // Opción 2 — Agregar palabras al diccionario
    // ---------------------------------------------------------------
    static void OptionAddWord()
    {
        Console.WriteLine("\n  Ingrese la palabra en INGLÉS y su equivalente en ESPAÑOL.");
        Console.WriteLine("  (Se agregará en ambas direcciones automáticamente)\n");

        Console.Write("  Palabra en inglés : ");
        string eng = Console.ReadLine()?.Trim() ?? "";

        Console.Write("  Palabra en español: ");
        string esp = Console.ReadLine()?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(eng) || string.IsNullOrWhiteSpace(esp))
        {
            Console.WriteLine("\n  [!] No se permiten campos vacíos.");
            return;
        }

        // Guardar en minúsculas para normalizar búsquedas
        eng = eng.ToLower();
        esp = esp.ToLower();

        bool updatedEn = enToEs.ContainsKey(eng);
        bool updatedEs = esToEn.ContainsKey(esp);

        enToEs[eng] = esp;
        esToEn[esp] = eng;

        if (updatedEn || updatedEs)
            Console.WriteLine($"\n  [✓] Entrada actualizada: \"{eng}\" ↔ \"{esp}\"");
        else
            Console.WriteLine($"\n  [✓] Palabra agregada correctamente: \"{eng}\" ↔ \"{esp}\"");
    }

    // ---------------------------------------------------------------
    // Menú principal
    // ---------------------------------------------------------------
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        while (true)
        {
            Console.WriteLine("\n==================== MENÚ ====================");
            Console.WriteLine("  1. Traducir una frase");
            Console.WriteLine("  2. Agregar palabras al diccionario");
            Console.WriteLine("  0. Salir");
            Console.WriteLine("==============================================");
            Console.Write("  Seleccione una opción: ");

            string option = Console.ReadLine()?.Trim();

            switch (option)
            {
                case "1":
                    OptionTranslate();
                    break;
                case "2":
                    OptionAddWord();
                    break;
                case "0":
                    Console.WriteLine("\n  ¡Hasta luego! / Goodbye!\n");
                    return;
                default:
                    Console.WriteLine("\n  [!] Opción no válida. Intente de nuevo.");
                    break;
            }
        }
    }
}
