using System;
using System.IO;
using System.Net;
using System.Text.Json;
using System.Text;
using System.Text.RegularExpressions;
using SW.Data;

namespace SW
{
    internal class Http
    {
        public void Start(CardRepository cardRepository)
        {
            var listener = new HttpListener();

            listener.Prefixes.Add("http://localhost:8080/");

            listener.Start();

            Console.WriteLine("Сайт запущен: http://localhost:8080/");

            while (true)
            {
                HttpListenerContext? context = null;

                try
                {
                    context = listener.GetContext();
                    var requestedPath = context.Request.Url?.LocalPath ?? "/";

                    if (context.Request.HttpMethod == "POST" &&
                        requestedPath.StartsWith("/admin/cards/", StringComparison.Ordinal) &&
                        !IsSameOriginAdminRequest(context.Request))
                    {
                        context.Response.StatusCode = 403;
                        context.Response.Close();
                        continue;
                    }

                    if (context.Request.HttpMethod == "GET" &&
                    requestedPath == "/api/cards")
                {
                    var search = context.Request.QueryString["q"] ?? "";
                    var cards = cardRepository.GetAll(search);
                    var json = JsonSerializer.Serialize(cards);
                    var bytes = Encoding.UTF8.GetBytes(json);

                    context.Response.ContentType = "application/json; charset=utf-8";
                    context.Response.ContentLength64 = bytes.Length;
                    context.Response.OutputStream.Write(bytes);
                    context.Response.Close();
                    continue;
                }

                    if (context.Request.HttpMethod == "GET" &&
                        requestedPath == "/api/admin/cards")
                    {
                        var cards = cardRepository.GetAll(includeHidden: true);
                        var json = JsonSerializer.Serialize(cards);
                        var bytes = Encoding.UTF8.GetBytes(json);

                        context.Response.ContentType = "application/json; charset=utf-8";
                        context.Response.ContentLength64 = bytes.Length;
                        context.Response.OutputStream.Write(bytes);
                        context.Response.Close();
                        continue;
                    }

                    const string imageRoutePrefix = "/api/cards/";
                    const string imageRouteSuffix = "/image";
                    if (context.Request.HttpMethod == "GET" &&
                        requestedPath.StartsWith(imageRoutePrefix, StringComparison.Ordinal) &&
                        requestedPath.EndsWith(imageRouteSuffix, StringComparison.Ordinal))
                    {
                        var idText = requestedPath[
                            imageRoutePrefix.Length..^imageRouteSuffix.Length];

                        if (!int.TryParse(idText, out var imageCardId))
                        {
                            context.Response.StatusCode = 404;
                            context.Response.Close();
                            continue;
                        }

                        var image = cardRepository.GetImage(imageCardId, out var contentType);
                        if (image == null)
                        {
                            context.Response.StatusCode = 404;
                            context.Response.Close();
                            continue;
                        }

                        context.Response.ContentType = contentType ?? "application/octet-stream";
                        context.Response.ContentLength64 = image.Length;
                        context.Response.OutputStream.Write(image);
                        context.Response.Close();
                        continue;
                    }

                    if (context.Request.HttpMethod == "POST" &&
                        requestedPath == "/admin/cards/create")
                    {
                        using var bodyReader = new StreamReader(context.Request.InputStream);
                        var form = System.Web.HttpUtility.ParseQueryString(bodyReader.ReadToEnd());

                        if (!int.TryParse(form["id"], out var cardId))
                        {
                            context.Response.StatusCode = 400;
                            context.Response.Close();
                            continue;
                        }

                        if (!cardRepository.SetVisibility(cardId, true))
                        {
                            context.Response.StatusCode = 404;
                            context.Response.Close();
                            continue;
                        }

                        context.Response.StatusCode = 303;
                        context.Response.RedirectLocation = "/admin.html";
                        context.Response.Close();
                        continue;
                    }

                    if (context.Request.HttpMethod == "POST" &&
                        requestedPath == "/admin/cards/update")
                    {
                        using var bodyReader = new StreamReader(context.Request.InputStream);
                        var form = System.Web.HttpUtility.ParseQueryString(bodyReader.ReadToEnd());
                        var number = form["number"] ?? "";
                        var name = form["name"] ?? "";
                        var type = form["type"] ?? "";
                        var setName = form["set_name"] ?? "";
                        var setCategory = form["set_category"] ?? "";

                        var costValid = TryReadOptionalNonNegativeInt(form["cost"], out var cost);
                        var hpValid = TryReadOptionalNonNegativeInt(form["hp"], out var hp);
                        var powerValid = TryReadOptionalNonNegativeInt(form["power"], out var power);
                        var upgradeHpValid = TryReadOptionalNonNegativeInt(form["upgrade_hp"], out var upgradeHp);
                        var upgradePowerValid = TryReadOptionalNonNegativeInt(form["upgrade_power"], out var upgradePower);
                        var validNumbers = costValid && hpValid && powerValid && upgradeHpValid && upgradePowerValid;

                        if (!IsValidCardInput(number, name) ||
                            string.IsNullOrWhiteSpace(type) ||
                            string.IsNullOrWhiteSpace(setName) ||
                            string.IsNullOrWhiteSpace(setCategory) ||
                            !validNumbers)
                        {
                            context.Response.StatusCode = 400;
                            context.Response.Close();
                            continue;
                        }

                        if (!int.TryParse(form["id"], out var cardId))
                        {
                            context.Response.StatusCode = 400;
                            context.Response.Close();
                            continue;
                        }

                        var card = new SW.Новая_папка.Card
                        {
                            Id = cardId,
                            Number = number.Trim(),
                            Name = name.Trim(),
                            Type = type.Trim(),
                            Cost = cost,
                            HP = hp,
                            Power = power,
                            UpgradeHP = upgradeHp,
                            UpgradePower = upgradePower,
                            Arena = form["arena"],
                            Trait = form["trait"],
                            Keyword = form["keyword"],
                            Rarity = form["rarity"],
                            SetName = setName.Trim(),
                            SetCategory = setCategory.Trim(),
                            Aspect = form["aspect"]
                        };

                        if (!cardRepository.Update(card))
                        {
                            context.Response.StatusCode = 409;
                            context.Response.Close();
                            continue;
                        }

                        context.Response.StatusCode = 303;
                        context.Response.RedirectLocation = "/admin.html";
                        context.Response.Close();
                        continue;
                    }

                    if (context.Request.HttpMethod == "POST" &&
                        requestedPath == "/admin/cards/delete")
                    {
                        using var bodyReader = new StreamReader(context.Request.InputStream);
                        var form = System.Web.HttpUtility.ParseQueryString(bodyReader.ReadToEnd());

                        if (!int.TryParse(form["id"], out var cardId))
                        {
                            context.Response.StatusCode = 400;
                            context.Response.Close();
                            continue;
                        }

                        if (!cardRepository.SetVisibility(cardId, false))
                        {
                            context.Response.StatusCode = 404;
                            context.Response.Close();
                            continue;
                        }

                        context.Response.StatusCode = 303;
                        context.Response.RedirectLocation = "/admin.html";
                        context.Response.Close();
                        continue;
                    }



                    if (requestedPath == "/")
                    requestedPath = "/index.html";

                    var siteFolder =
                    @"C:\Users\Семёнов\WebstormProjects\untitled2";

                    var filePath = Path.Combine(
                    siteFolder,
                    requestedPath.TrimStart('/'));

                    if (!File.Exists(filePath))
                {
                    context.Response.StatusCode = 404;
                    context.Response.Close();
                    continue;
                }

                    var extension = Path.GetExtension(filePath);

                    if (extension == ".css")
                    context.Response.ContentType = "text/css; charset=utf-8";
                else if (extension == ".js")
                    context.Response.ContentType = "text/javascript; charset=utf-8";
                else if (extension == ".webp")
                    context.Response.ContentType = "image/webp";
                else if (extension == ".svg")
                    context.Response.ContentType = "image/svg+xml";
                else
                    context.Response.ContentType = "text/html; charset=utf-8";

                    if (extension == ".webp")
                {
                    var image = File.ReadAllBytes(filePath);
                    context.Response.OutputStream.Write(
                        image, 0, image.Length);
                    context.Response.Close();
                }
                else
                {
                    using var writer =
                        new StreamWriter(context.Response.OutputStream);

                    var page = File.ReadAllText(filePath);
                    if (requestedPath == "/index.html")
                    {
                        page = Template.RenderCards(page, cardRepository.GetAll());
                    }

                    writer.Write(page);
                    }
                }
                catch (Exception exception)
                {
                    Console.WriteLine($"Ошибка обработки запроса: {exception.Message}");

                    if (context != null)
                    {
                        try
                        {
                            context.Response.StatusCode = 500;
                            context.Response.Close();
                        }
                        catch
                        {
                        }
                    }
                }
            }

        }
        private static bool IsValidCardInput(string? number, string? name)
        {
            bool validNumber = Regex.IsMatch(
                number ?? "",
                @"^[0-9]{3}/[0-9]{1,3}$");

            var cleanName = name?.Trim() ?? "";
            bool validName = cleanName.Length > 0 &&
                             cleanName.Length <= 100 &&
                             !Regex.IsMatch(cleanName, @"\p{C}");

            return validNumber && validName;
        }

        private static bool TryReadOptionalNonNegativeInt(string? value, out int? number)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                number = null;
                return true;
            }

            if (int.TryParse(value, out var parsed) && parsed >= 0)
            {
                number = parsed;
                return true;
            }

            number = null;
            return false;
        }

        private static bool IsSameOriginAdminRequest(HttpListenerRequest request)
        {
            var origin = request.Headers["Origin"];
            return Uri.TryCreate(origin, UriKind.Absolute, out var originUri) &&
                   originUri.Scheme == Uri.UriSchemeHttp &&
                   originUri.Host.Equals("localhost", StringComparison.OrdinalIgnoreCase) &&
                   originUri.Port == 8080;
        }
    }
}