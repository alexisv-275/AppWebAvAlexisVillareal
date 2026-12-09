using System;
using System.Data;
using System.Collections.Generic;
using System.Configuration;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;
using WebAppPoliMusicV4.Models;
using System.IO;
using System.Text.RegularExpressions;
using System.Web.UI;
using WebAppPoliMusicV4.ServiceReferenceSong;

namespace WebAppPoliMusicV4
{
    public partial class Song : Page
    {
        private static readonly HttpClient RestClient = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
        private static readonly XmlSerializer SongSerializer =
            new XmlSerializer(typeof(SongCollection));
 
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
                return;

            RegisterAsyncTask(new PageAsyncTask(LoadSongsRestXml));
            LoadSongsSoap();
        }

        private void LoadSongsSoap()
        {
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

        private async Task LoadSongsRestXml()
        {
            try
            {
                string url = ConfigurationManager.AppSettings["ApiSongUrl"];
                using (var request = new HttpRequestMessage(HttpMethod.Get, url))
                {
                    request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/xml"));
                    using (var response = await RestClient.SendAsync(request))
                    {
                        response.EnsureSuccessStatusCode();
                        using (var stream = await response.Content.ReadAsStreamAsync())
                        using (var reader = XmlReader.Create(stream, new XmlReaderSettings
                        {
                            DtdProcessing = DtdProcessing.Prohibit,
                            XmlResolver = null
                        }))
                        {
                            var songs = (List<SongModel>)SongSerializer.Deserialize(reader);
                            gridViewSongRestXml.DataSource = songs;
                            gridViewSongRestXml.DataBind();
                        }
                    }
                }
            }
            catch (Exception error) when (error is HttpRequestException || error is TaskCanceledException ||
                error is InvalidOperationException || error is XmlException)
            {
                System.Diagnostics.Trace.TraceError("Error consultando PoliMusic por REST: {0}", error);
                restStatus.Text = "No se pudo cargar REST. Comprueba que la Web API y SQL Server estén disponibles.";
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