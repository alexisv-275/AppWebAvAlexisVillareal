using System;
using System.Data;
using System.IO;
using System.Text.RegularExpressions;
using System.Web.UI;
using WebAppPoliMusicV4.ServiceReferenceSong;

namespace WebAppPoliMusicV4
{
    public partial class Song : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
                return;

            try
            {
                using (var client = new WebServiceSongSoapClient())
                using (DataSet dataSet = client.ReadDataSet())
                {
                    gridViewSong.DataSource = client.Read();
                    gridViewSong.DataBind();
                    if (dataSet != null && dataSet.Tables.Count != 0)
                    {
                        gridViewSong1.DataSource = dataSet.Tables[0];
                        gridViewSong1.DataBind();
                    }
                }
            }
            catch (Exception exception) when (exception is System.Net.WebException ||
                exception is System.Web.Services.Protocols.SoapException ||
                exception is InvalidOperationException)
            {
                System.Diagnostics.Trace.TraceError("Error consultando PoliMusic por SOAP: {0}", exception);
                status.Text = "No se pudo cargar el catálogo. Comprueba que el servicio SOAP y SQL Server estén disponibles.";
            }
        }

        protected string AudioUrl(object storedPath)
        {
            const string prefix = "~/songFiles/";
            string path = Convert.ToString(storedPath);
            if (!path.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                return null;

            string name = path.Substring(prefix.Length);
            if (!Regex.IsMatch(name, @"\A[A-Za-z0-9][A-Za-z0-9 _.-]*\.mp3\z", RegexOptions.IgnoreCase))
                return null;

            string localPath = "~/SongFiles/" + name;
            return File.Exists(Server.MapPath(localPath)) ? ResolveUrl("~/SongFiles/" + Uri.EscapeDataString(name)) : null;
        }
    }
}