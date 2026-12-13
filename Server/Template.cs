using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using SW.Новая_папка;

namespace SW
{
    internal static class Template
    {
        public static string RenderCards(string template, List<Card> cards)
        {
            const string eachPattern =
                @"\{\{#each Cards\}\}([\s\S]*?)\{\{/each\}\}";

            template = Regex.Replace(template, eachPattern, match =>
            {
                var rowTemplate = match.Groups[1].Value;
                var rows = new StringBuilder();

                foreach (var card in cards)
                {
                    var row = rowTemplate
                        .Replace("{{Number}}", WebUtility.HtmlEncode(card.Number ?? ""))
                        .Replace("{{Name}}", WebUtility.HtmlEncode(card.Name ?? ""))
                        .Replace("{{Type}}", WebUtility.HtmlEncode(card.Type ?? ""));

                    rows.Append(row);
                }

                return rows.ToString();
            });

            const string ifPattern =
                @"\{\{#if HasCards\}\}([\s\S]*?)\{\{else\}\}([\s\S]*?)\{\{/if\}\}";

            template = Regex.Replace(template, ifPattern, match =>
                cards.Count > 0
                    ? match.Groups[1].Value
                    : match.Groups[2].Value);

            return template.Replace("{{ResultCount}}", cards.Count.ToString());
        }
    }
}