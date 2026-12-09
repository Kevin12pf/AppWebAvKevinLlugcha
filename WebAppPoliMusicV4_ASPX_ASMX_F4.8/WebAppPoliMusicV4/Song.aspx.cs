using System;
using System.Data;
using System.Web;
using System.Web.UI;

namespace WebAppPoliMusicV4
{
    public partial class Song : Page
    {
        protected void Page_Load(object sender, EventArgs e)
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
                    litError.Text = "<div class=\"alert alert-danger\">No fue posible consumir el WebService SOAP. " +
                        "Verifique que el proyecto <strong>WebServicePoliMusicV4</strong> esté en ejecución en " +
                        "<code>http://localhost:52320/</code>.<br /><small>" +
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
