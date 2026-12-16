using System.Net;
using System.Text;

namespace CropManagement.BLL.Service.Impelementation
{
    /// <summary>Branded HTML layout shared by every e-mail the system sends.</summary>
    public static class EmailTemplate
    {
        public const string Marker = "data-agrichain-email";

        /// <summary>Wraps an HTML fragment in the AgriChain e-mail layout.</summary>
        public static string Wrap(string title, string contentHtml)
        {
            var safeTitle = WebUtility.HtmlEncode(title);
            return $@"<!DOCTYPE html>
<html lang=""en"">
<head>
<meta charset=""utf-8"">
<meta name=""viewport"" content=""width=device-width,initial-scale=1"">
<title>{safeTitle}</title>
<style>
  body {{ margin:0; padding:0; background:#eef4ef; }}
  p {{ margin:0 0 14px; }}
  ul {{ margin:0 0 14px; padding-left:20px; }}
  li {{ margin:0 0 8px; }}
</style>
</head>
<body {Marker}=""1"" style=""margin:0;padding:0;background:#eef4ef;font-family:'Segoe UI',Arial,Helvetica,sans-serif;color:#26352b;"">
<table role=""presentation"" width=""100%"" cellpadding=""0"" cellspacing=""0"" style=""background:#eef4ef;padding:28px 12px;"">
 <tr><td align=""center"">
  <table role=""presentation"" width=""600"" cellpadding=""0"" cellspacing=""0"" style=""width:100%;max-width:600px;"">
   <tr><td style=""background:#0f6b2f;background-image:linear-gradient(135deg,#0b5a27,#1f9d43);border-radius:16px 16px 0 0;padding:26px 32px;"">
     <div style=""font-size:26px;font-weight:800;color:#ffffff;letter-spacing:.3px;"">&#127807; AgriChain</div>
     <div style=""font-size:13px;color:#cfeedc;margin-top:4px;"">From Farm to Market&hellip; with Full Traceability</div>
   </td></tr>
   <tr><td style=""background:#ffffff;padding:32px;border-left:1px solid #dfe9e1;border-right:1px solid #dfe9e1;"">
     <h1 style=""margin:0 0 18px;font-size:22px;line-height:1.3;color:#0f4d24;"">{safeTitle}</h1>
     <div style=""font-size:15px;line-height:1.65;color:#33423a;"">{contentHtml}</div>
   </td></tr>
   <tr><td style=""background:#f7faf8;border:1px solid #dfe9e1;border-top:0;border-radius:0 0 16px 16px;padding:18px 32px;font-size:12px;color:#7a8b80;text-align:center;"">
     This is an automated message from AgriChain. Please do not reply to this email.<br>
     &copy; {DateTime.Now.Year} AgriChain &middot; Agricultural Crop Yield &amp; Supply Chain Tracker
   </td></tr>
  </table>
 </td></tr>
</table>
</body>
</html>";
        }

        /// <summary>A two-column label/value table (used by the summary report).</summary>
        public static string Table(IEnumerable<(string Label, string Value)> rows)
        {
            var sb = new StringBuilder(
                "<table role=\"presentation\" width=\"100%\" cellpadding=\"0\" cellspacing=\"0\" style=\"border-collapse:collapse;border:1px solid #e3ece5;border-radius:10px;\">");
            var i = 0;
            foreach (var (label, value) in rows)
            {
                var bg = i++ % 2 == 0 ? "#ffffff" : "#f5faf6";
                sb.Append($"<tr style=\"background:{bg};\">")
                  .Append("<td style=\"padding:11px 16px;border-bottom:1px solid #e3ece5;color:#5b6d61;\">").Append(WebUtility.HtmlEncode(label)).Append("</td>")
                  .Append("<td style=\"padding:11px 16px;border-bottom:1px solid #e3ece5;text-align:right;font-weight:700;color:#0f4d24;\">").Append(WebUtility.HtmlEncode(value)).Append("</td>")
                  .Append("</tr>");
            }
            sb.Append("</table>");
            return sb.ToString();
        }

        /// <summary>A highlighted note box.</summary>
        public static string Callout(string textHtml, string color = "#1f9d43")
            => $"<div style=\"border-left:4px solid {color};background:#f5faf6;padding:12px 16px;border-radius:0 8px 8px 0;margin:0 0 14px;\">{textHtml}</div>";
    }
}
