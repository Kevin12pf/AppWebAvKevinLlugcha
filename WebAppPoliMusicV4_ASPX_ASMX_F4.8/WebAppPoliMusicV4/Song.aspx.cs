using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI;
using Newtonsoft.Json;
using WebAppPoliMusicV4.Models;

namespace WebAppPoliMusicV4
{
    public partial class Song : Page
    {
        protected async void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                try
                {
                    BindData();
                    BindDataSet();
                }
                catch (Exception ex)
                {
                    litError.Text += "<div class=\"alert alert-danger\">No fue posible consumir el WebService SOAP. " +
                        "Verifique que el proyecto <strong>WebServicePoliMusicV4</strong> esté en ejecución en " +
                        "<code>http://localhost:52320/</code>.<br /><small>" +
                        HttpUtility.HtmlEncode(ex.Message) + "</small></div>";
                }

                await LoadSongsRestXml();
            }
        }

        /// <summary>
        /// Consume la Web API REST + XML (WebApiPoliMusicRestXMLV4) y llena el GridView gridViewSongRestXml.
        /// </summary>
        private async Task LoadSongsRestXml()
        {
            string apiSongUrl = ConfigurationManager.AppSettings["ApiSongUrl"].ToString();
            using (HttpClient client = new HttpClient())
            {
                try
                {
                    HttpResponseMessage response = await client.GetAsync(apiSongUrl);
                    response.EnsureSuccessStatusCode();

                    string json = await response.Content.ReadAsStringAsync();
                    var songs = JsonConvert.DeserializeObject<List<SongModel>>(json);

                    gridViewSongRestXml.DataSource = songs;
                    gridViewSongRestXml.DataBind();
                }
                catch (Exception ex)
                {
                    litError.Text += "<div class=\"alert alert-danger\">No fue posible consumir la Web API REST. " +
                        "Verifique que el proyecto <strong>WebApiPoliMusicRestXMLV4</strong> esté en ejecución en " +
                        "<code>http://localhost:52322/</code>.<br /><small>" +
                        HttpUtility.HtmlEncode(ex.Message) + "</small></div>";
                }
            }
        }

        private void BindData()
        {
            ServiceReferenceSong.Song[] songs = new ServiceReferenceSong.WebServiceSongSoapClient().Read();
            if (songs != null && songs.Length > 0)
            {
                gridViewSong.DataSource = songs;
                gridViewSong.DataBind();
            }
        }

        private void BindDataSet()
        {
            DataTable dtSong = new ServiceReferenceSong.WebServiceSongSoapClient().ReadDataSet().Tables[0];
            if (dtSong != null && dtSong.Rows.Count > 0)
            {
                gridViewSong1.DataSource = dtSong;
                gridViewSong1.DataBind();
            }
        }
    }
}
