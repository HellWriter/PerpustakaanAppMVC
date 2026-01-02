using PerpustakaanAppMVC.Model.Entity;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PerpustakaanAppMVC.Model.Repository
{
    public class MahasiswaRestApiRepository
    {
        public int Create(Mahasiswa mhs)
        {
            string BaseUrl = "http://latihan.coding4ever.net:5555/";
            string endpoint = "api/Mahasiswa";

            var client = new RestClient(BaseUrl);

            var request = new RestRequest(endpoint, Method.POST);

            request.AddJsonBody(mhs);

            var response = client.Execute(request);

            var result = response.Content.IndexOf("1") > 0 ? 1 : 0;
            return result;
        }
        public int Update(Mahasiswa mhs)
        {
            string BaseUrl = "http://latihan.coding4ever.net:5555/";
            string endpoint = "api/Mahasiswa/{npm}";

            var client = new RestClient(BaseUrl);

            var request = new RestRequest(endpoint, Method.PUT);

            request.AddJsonBody(mhs);

            request.AddUrlSegment("npm", mhs.Npm);

            var response = client.Execute(request);

            var result = response.Content.IndexOf("1") > 0 ? 1 : 0;
            return result;
        }
        public int Delete(Mahasiswa mhs)
        {
            string BaseUrl = "http://latihan.coding4ever.net:5555/";
            string endpoint = "api/Mahasiswa/{npm}";

            var client = new RestClient(BaseUrl);

            var request = new RestRequest(endpoint, Method.DELETE);

            request.AddUrlSegment("npm", mhs.Npm);

            var response = client.Execute(request);

            var result = response.Content.IndexOf("1") > 0 ? 1 : 0;
            return result;
        }

        public List<Mahasiswa> ReadAll()
        {
            string BaseUrl = "http://latihan.coding4ever.net:5555/";
            string endpoint = "api/Mahasiswa";

            var client = new RestClient(BaseUrl);

            var request = new RestRequest(endpoint, Method.GET);

            var response = client.Execute<List<Mahasiswa>>(request);

            return response.Data;
        }

        public List<Mahasiswa> ReadByNama(string nama)
        {
            string BaseUrl = "http://latihan.coding4ever.net:5555/";
            string endpoint = "api/Mahasiswa/ByNama/{nama}";

            var client = new RestClient(BaseUrl);

            var request = new RestRequest(endpoint, Method.GET);

            request.AddUrlSegment("nama", nama);

            var response = client.Execute<List<Mahasiswa>>(request);

            return response.Data;
        }

        public Mahasiswa ReadByNpm(string npm)
        {
            throw new NotImplementedException();
        }
    }
}
