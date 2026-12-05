using System.Collections.Generic;
using System.Text;

namespace Overscan
{
    /// <summary>
    /// Opera Freestyle start page, tuned for a television screen.
    /// </summary>
    internal static class HomePage
    {
        public const string BaseUrl = "https://overscan.start/";

        public static string Build(IList<Bookmark> favourites, IList<Bookmark> history, string searchUrl)
        {
            var html = new StringBuilder();
            html.Append(@"<!doctype html><html><head><meta charset='utf-8'>
<meta name='viewport' content='width=device-width, initial-scale=1'>
<title>Opera Freestyle</title><style>
  *{box-sizing:border-box}
  :root{color-scheme:dark}
  body{margin:0;padding:48px 6vw 40px;background:radial-gradient(ellipse at 50% 0%,#321014 0%,#160d12 35%,#090a0d 78%);
       color:#f4f4f6;font-family:'Samsung One','Helvetica Neue',Arial,sans-serif;-webkit-font-smoothing:antialiased;min-height:100vh}
  .top{display:flex;align-items:center;justify-content:space-between;margin-bottom:42px}
  .brand{display:flex;align-items:center;gap:15px}
  .mark{width:48px;height:48px;border:5px solid #ff1b3d;border-right-color:#ff5269;border-radius:50%;box-shadow:0 0 24px #ff173b55}
  h1{margin:0;font-size:42px;font-weight:750;letter-spacing:-1.2px}
  h1 span{color:#ff2949}
  .tag{color:#a7a0a5;font-size:17px;letter-spacing:2px;text-transform:uppercase}
  .hero{text-align:center;margin:26px auto 46px;max-width:1000px}
  .eyebrow{color:#ff5269;font-size:16px;font-weight:700;letter-spacing:4px;text-transform:uppercase;margin-bottom:12px}
  .hero h2{font-size:48px;line-height:1.08;margin:0 0 14px;font-weight:750;letter-spacing:-1.4px}
  .hero p{font-size:21px;color:#aaa4aa;margin:0 0 28px}
  .search{display:flex;align-items:center;gap:12px;max-width:820px;margin:0 auto;padding:10px 12px 10px 24px;background:#1a171c;border:2px solid #493039;border-radius:18px;box-shadow:0 12px 45px #0008}
  .search:focus-within{border-color:#ff2949;box-shadow:0 0 0 3px #ff294922,0 12px 45px #0008}
  .search input{flex:1;min-width:0;background:transparent;border:0;outline:0;color:#fff;font-size:23px;padding:12px 4px;font-family:inherit}
  .search input::placeholder{color:#827980}
  .search button{border:0;border-radius:12px;background:#ff2949;color:white;font-size:19px;font-weight:700;padding:15px 28px;font-family:inherit}
  .section{max-width:1500px;margin:0 auto 30px}
  .section h3{margin:0 0 17px;color:#ff5269;font-size:17px;font-weight:750;letter-spacing:2.5px;text-transform:uppercase}
  .grid{display:flex;flex-wrap:wrap;margin:-8px}
  a.tile{display:block;width:calc(20% - 16px);min-width:190px;margin:8px;padding:19px 20px;background:linear-gradient(145deg,#211b21,#151318);
         border:1px solid #3b2b33;border-radius:15px;text-decoration:none;color:#f4f4f6;transition:background .12s,border-color .12s,transform .12s}
  a.tile:hover,a.tile:focus{background:#302029;border-color:#ff2949;outline:0;transform:translateY(-2px)}
  a.tile .host{display:block;font-size:22px;font-weight:700;overflow:hidden;white-space:nowrap;text-overflow:ellipsis}
  a.tile .name{display:block;margin-top:6px;font-size:16px;color:#a9a0a7;overflow:hidden;white-space:nowrap;text-overflow:ellipsis}
  .empty{color:#8e858c;font-size:18px;padding:8px 2px 0}
  .quick{display:flex;flex-wrap:wrap;gap:12px;justify-content:center;margin-top:26px}
  .quick a{padding:10px 18px;border:1px solid #493039;border-radius:999px;color:#e8dfe4;text-decoration:none;font-size:17px;background:#1a1419}
  .quick a:hover,.quick a:focus{border-color:#ff2949;background:#2b1820;outline:0}
  .hint{max-width:1500px;margin:44px auto 0;padding-top:20px;border-top:1px solid #33242b;color:#827981;font-size:16px;line-height:1.7;text-align:center}
  .hint b{color:#c8bfc5;font-weight:700}
  @media(max-width:1100px){body{padding:30px 4vw}.hero h2{font-size:38px}a.tile{width:calc(33.333% - 16px)}}
</style></head><body>
<div class='top'><div class='brand'><div class='mark'></div><h1>Opera <span>Freestyle</span></h1></div><div class='tag'>Your web. Your screen.</div></div>
<section class='hero'>
  <div class='eyebrow'>Browse without limits</div>
  <h2>Make the big screen yours.</h2>
  <p>Search the web or jump straight into your favourite sites.</p>
  <form class='search' action='https://www.google.com/search' method='get'>
    <input type='search' name='q' placeholder='Search Google or enter an address' autocomplete='off' />
    <button type='submit'>Search</button>
  </form>
  <div class='quick'>
    <a href='https://www.youtube.com/'>YouTube</a>
    <a href='https://www.netflix.com/'>Netflix</a>
    <a href='https://www.twitch.tv/'>Twitch</a>
    <a href='https://www.google.com/'>Google</a>
  </div>
</section>
");
            if (favourites.Count > 0)
            {
                html.Append("<section class='section'><h3>Speed dial</h3>");
                AppendGrid(html, favourites, 12, "fav");
                html.Append("</section>");
            }
            else
            {
                html.Append("<section class='section'><h3>Speed dial</h3><div class='empty'>Your favourite pages will appear here. Press <b>8</b> while browsing to save a page.</div></section>");
            }

            if (history.Count > 0)
            {
                html.Append("<section class='section'><h3>Recently visited</h3>");
                AppendGrid(html, history, 8, "recent");
                html.Append("</section>");
            }

            html.Append(@"<div class='hint'>
<b>0</b> address bar &nbsp;·&nbsp; <b>7</b> remote guide &nbsp;·&nbsp; <b>9</b> home screen &nbsp;·&nbsp;
<b>CH ▲ / ▼</b> scrolls the page<br/>
Move the pointer with the D-pad and press OK to click. Press <b>8</b> on a page to add it to Speed dial.
</div></body></html>");
            return html.ToString();
        }

        private static void AppendGrid(StringBuilder html, IList<Bookmark> items, int limit, string kind)
        {
            html.Append("<div class='grid'>");
            for (int i = 0; i < items.Count && i < limit; i++)
            {
                Bookmark item = items[i];
                html.Append("<a class='tile' data-kind='").Append(kind)
                    .Append("' href='").Append(Escape(item.Url)).Append("'>")
                    .Append("<span class='host'>").Append(Escape(HostOf(item.Url))).Append("</span>")
                    .Append("<span class='name'>").Append(Escape(item.Title)).Append("</span>")
                    .Append("</a>");
            }
            html.Append("</div>");
        }

        private static string HostOf(string url)
        {
            string rest = url ?? string.Empty;
            int scheme = rest.IndexOf("://", System.StringComparison.Ordinal);
            if (scheme > 0) rest = rest.Substring(scheme + 3);
            int slash = rest.IndexOf('/');
            if (slash > 0) rest = rest.Substring(0, slash);
            return rest.StartsWith("www.", System.StringComparison.Ordinal) ? rest.Substring(4) : rest;
        }

        private static string Escape(string value)
        {
            return (value ?? string.Empty)
                .Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;")
                .Replace("'", "&#39;").Replace("\"", "&quot;");
        }
    }
}