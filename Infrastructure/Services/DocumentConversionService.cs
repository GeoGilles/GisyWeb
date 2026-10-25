// Infrastructure/Services/DocumentConversionService.cs
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using System.Text;
using Ganss.Xss;
using Markdig;

namespace GisyWeb.Infrastructure.Services
{
    public class DocumentConversionService
    {
        private readonly HtmlSanitizer _sanitizer;

        public DocumentConversionService()
        {
            _sanitizer = new HtmlSanitizer();
            _sanitizer.AllowedAttributes.Add("class");
            _sanitizer.AllowedAttributes.Add("style");
            _sanitizer.AllowedAttributes.Add("src");
            _sanitizer.AllowedAttributes.Add("alt");
            _sanitizer.AllowedAttributes.Add("href");
            _sanitizer.AllowedAttributes.Add("id");

            _sanitizer.AllowedTags.Add("h1");
            _sanitizer.AllowedTags.Add("h2");
            _sanitizer.AllowedTags.Add("h3");
            _sanitizer.AllowedTags.Add("h4");
            _sanitizer.AllowedTags.Add("h5");
            _sanitizer.AllowedTags.Add("h6");
            _sanitizer.AllowedTags.Add("table");
            _sanitizer.AllowedTags.Add("thead");
            _sanitizer.AllowedTags.Add("tbody");
            _sanitizer.AllowedTags.Add("tr");
            _sanitizer.AllowedTags.Add("td");
            _sanitizer.AllowedTags.Add("th");
            _sanitizer.AllowedTags.Add("ul");
            _sanitizer.AllowedTags.Add("ol");
            _sanitizer.AllowedTags.Add("li");
            _sanitizer.AllowedTags.Add("strong");
            _sanitizer.AllowedTags.Add("em");
            _sanitizer.AllowedTags.Add("p");
            _sanitizer.AllowedTags.Add("br");
            _sanitizer.AllowedTags.Add("hr");
            _sanitizer.AllowedTags.Add("blockquote");
            _sanitizer.AllowedTags.Add("pre");
            _sanitizer.AllowedTags.Add("code");
            _sanitizer.AllowedTags.Add("a");
            _sanitizer.AllowedTags.Add("img");
            _sanitizer.AllowedTags.Add("span");
            _sanitizer.AllowedTags.Add("div");
        }

        /// <summary>
        /// Convertit un fichier .docx en HTML structuré
        /// </summary>
        public async Task<(string contenuHtml, string contenuTexte)> ConvertirDocxEnHtmlAsync(Stream stream)
        {
            return await Task.Run(() =>
            {
                using (WordprocessingDocument doc = WordprocessingDocument.Open(stream, false))
                {
                    var body = doc.MainDocumentPart?.Document.Body;
                    if (body == null) return (string.Empty, string.Empty);

                    StringBuilder html = new StringBuilder();
                    StringBuilder texte = new StringBuilder();

                    foreach (var element in body.Elements())
                    {
                        if (element is Paragraph paragraph)
                        {
                            var styleId = paragraph.ParagraphProperties?.ParagraphStyleId?.Val?.Value;
                            string contenu = paragraph.InnerText;

                            if (!string.IsNullOrEmpty(styleId) && styleId.StartsWith("Heading"))
                            {
                                int level = 1;
                                if (styleId.Length > 7) int.TryParse(styleId.Substring(7), out level);
                                level = Math.Clamp(level, 1, 6);
                                html.Append($"<h{level}>{contenu}</h{level}>");
                            }
                            else
                            {
                                html.Append($"<p>{contenu}</p>");
                            }
                            texte.AppendLine(contenu);
                        }
                        else if (element is Table table)
                        {
                            html.Append("<table>");
                            bool firstRow = true;
                            foreach (var row in table.Elements<TableRow>())
                            {
                                html.Append("<tr>");
                                foreach (var cell in row.Elements<TableCell>())
                                {
                                    if (firstRow)
                                        html.Append($"<th>{cell.InnerText}</th>");
                                    else
                                        html.Append($"<td>{cell.InnerText}</td>");
                                    texte.Append(cell.InnerText + " ");
                                }
                                html.Append("</tr>");
                                texte.AppendLine();
                                firstRow = false;
                            }
                            html.Append("</table>");
                        }
                    }

                    return (_sanitizer.Sanitize(html.ToString()), texte.ToString().Trim());
                }
            });
        }

        /// <summary>
        /// Convertit du Markdown en HTML structuré avec Markdig
        /// </summary>
        public string ConvertirMarkdownEnHtml(string markdown)
        {
            if (string.IsNullOrWhiteSpace(markdown))
                return string.Empty;

            var pipeline = new MarkdownPipelineBuilder()
                .UseAdvancedExtensions()
                .UseBootstrap()
                .Build();

            var html = Markdown.ToHtml(markdown, pipeline);
            return _sanitizer.Sanitize(html);
        }
    }
}