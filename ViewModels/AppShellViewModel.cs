using ApiRpgEtec.Services.Usuarios;
using System;
using System.Collections.Generic;
using System.Text;
using Azure.Storage.Blobs;

namespace ApiRpgEtec.ViewModels
{
    public class AppShellViewModel : BaseViewModel
    {
        private UsuariosServices uService;
        private static string conexaoAzureStorage = "DefaultEndpointsProtocol=https;AccountName=arturetec;AccountKey=PNSg1GwXJKl1xP+00M9ZZg+HXBs0sFPpkcIdlSEa6dxtYh0fRcih5cd2DbsZIYDaR+KUZWAght3Z+ASts3XuqQ==;EndpointSuffix=core.windows.net";
        private static string container = "arquivos"; //conteiner

        public AppShellViewModel()
        {
            string token = Preferences.Get("UsuarioToken", string.Empty);
            uService = new UsuariosServices(token);

            CarregarUsuarioAzure();
        }

        private byte[] foto;
        public byte[] Foto
        {
            get => foto;
            set
            {
                foto = value;
                OnPropertyChanged();
            }
        }

        public async void CarregarUsuarioAzure()
        {
            try
            {
                int usuarioId = Preferences.Get("UsuarioId", 0);
                string filename = $"{usuarioId}.jpg";
                var blobClient = new BlobClient(conexaoAzureStorage, container, filename);

                if (blobClient.Exists())
                {
                    byte[] fileBytes;

                    using (MemoryStream ms = new MemoryStream())
                    {
                        blobClient.OpenRead().CopyTo(ms);
                        fileBytes = ms.ToArray();
                    }
                    Foto = fileBytes;
                }
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage
                    .DisplayAlert("Ops", ex.Message + " Detalhes: " + ex.InnerException, "Ok");
            }
        }
    }
}
