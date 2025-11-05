// lee archivos y separa entradas regex (prefijo re:) de literales
var basePath = Path.Combine(app.Environment.ContentRootPath, "Resources");
var files = new[] { "profanity-base.txt", "profanity-local-variants.txt" };
var literals = new HashSet<string>();
var regexes = new List<Regex>();

foreach (var f in files)
{
    var path = Path.Combine(basePath, f);
    if (!File.Exists(path)) continue;

    foreach (var line in File.ReadAllLines(path))
    {
        var t = line.Trim();
        if (string.IsNullOrWhiteSpace(t) || t.StartsWith("#")) continue;

        if (t.StartsWith("re:"))
            regexes.Add(new Regex(t[3..], RegexOptions.Compiled | RegexOptions.IgnoreCase));
        else
            literals.Add(t);
    }
}