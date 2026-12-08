using System.Configuration;
using System.Data;
using System.Web.Services;
using System.Web.Services.Description;
using System.Web.Services.Protocols;

namespace WebAppPoliMusicV4.ServiceReferenceSong
{
    public class Song
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Path { get; set; }
        [System.Xml.Serialization.XmlElement(IsNullable = true)]
        public int? Plays { get; set; }
    }

    [WebServiceBinding(Name = "WebServiceSongSoap", Namespace = ContractNamespace)]
    public class WebServiceSongSoapClient : SoapHttpClientProtocol
    {
        private const string ContractNamespace = "http://tempuri.org/";

        public WebServiceSongSoapClient()
        {
            Url = ConfigurationManager.AppSettings["WebServiceSongUrl"];
            Timeout = 10000;
        }

        [SoapDocumentMethod(ContractNamespace + "Read", RequestNamespace = ContractNamespace,
            ResponseNamespace = ContractNamespace, Use = SoapBindingUse.Literal,
            ParameterStyle = SoapParameterStyle.Wrapped)]
        public Song[] Read()
        {
            return (Song[])Invoke("Read", new object[] {  })[0];
        }

        [SoapDocumentMethod(ContractNamespace + "ReadDataSet", RequestNamespace = ContractNamespace,
            ResponseNamespace = ContractNamespace, Use = SoapBindingUse.Literal,
            ParameterStyle = SoapParameterStyle.Wrapped)]
        public DataSet ReadDataSet()
        {
            return (DataSet)Invoke("ReadDataSet", new object[] {  })[0];
        }

        [SoapDocumentMethod(ContractNamespace + "Create", RequestNamespace = ContractNamespace,
            ResponseNamespace = ContractNamespace, Use = SoapBindingUse.Literal,
            ParameterStyle = SoapParameterStyle.Wrapped)]
        public int Create(string name, string path)
        {
            return (int)Invoke("Create", new object[] { name, path })[0];
        }

        [SoapDocumentMethod(ContractNamespace + "Update", RequestNamespace = ContractNamespace,
            ResponseNamespace = ContractNamespace, Use = SoapBindingUse.Literal,
            ParameterStyle = SoapParameterStyle.Wrapped)]
        public int Update(int idSong, string name, string path)
        {
            return (int)Invoke("Update", new object[] { idSong, name, path })[0];
        }

        [SoapDocumentMethod(ContractNamespace + "Delete", RequestNamespace = ContractNamespace,
            ResponseNamespace = ContractNamespace, Use = SoapBindingUse.Literal,
            ParameterStyle = SoapParameterStyle.Wrapped)]
        public int Delete(int idSong)
        {
            return (int)Invoke("Delete", new object[] { idSong })[0];
        }
    }
}