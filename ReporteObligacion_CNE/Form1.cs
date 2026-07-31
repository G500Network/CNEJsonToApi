using System.Configuration;
using RestSharp;


namespace ReporteObligacion_CNE
{
    public partial class Form1 : Form
    {
        string comentario = "";
        public Form1()
        {
            InitializeComponent();
            txt_permiso.Text = ConfigurationManager.AppSettings["PERMISO"];
        }


        private void btn_SeleccionarJson_Click(object sender, EventArgs e)
        {
            openFileDialog1.ShowDialog();
            string filename = openFileDialog1.FileName;
            txt_JsonFilePath.Text = filename;
        }

        private void btn_SeleccionCer_Click(object sender, EventArgs e)
        {
            openFileDialog2.ShowDialog();
            string filename = openFileDialog2.FileName;
            txt_cerFilePath.Text = filename;
        }

        private void btn_SeleccionarKey_Click(object sender, EventArgs e)
        {
            openFileDialog3.ShowDialog();
            string filename = openFileDialog3.FileName;
            txt_keyFilePath.Text = filename;
        }

        private async void btn_Enviar_Click(object sender, EventArgs e)
        {
            //TODO: Validar campos
            comentario = "";
            bool completo = ValidarCampos();

            if (completo)
            {

                //Crear CadenaOriginal

                DateTime newDate = new DateTime(2026, 07, 30);
                string dateString = newDate.ToString("dd/MM/yyyy");

               string cadenaOriginal = SelloDigital.CreateCadenaOriginal(txt_permiso.Text, txt_JsonFilePath.Text, ConfigurationManager.AppSettings["CUENTA_OPE"], dateString);
                txt_Respuesta.Text = cadenaOriginal;

                //Firmar cadena original. 
                string selloDigital = SelloDigital.CreateSelloDigital(cadenaOriginal, txt_password.Text, txt_keyFilePath.Text);
                txt_Respuesta.Text += selloDigital;

                //Enviar
                txt_Respuesta.Text += "\r\nEnviando...";

                var clientCNE = new RestClient(ConfigurationManager.AppSettings["URL_BASE"]);

                var request = new RestRequest("/api/masivos/Reporte");

                //Headers
                request.AddHeader("accept", "*/*");
                request.AddHeader("X-API-KEY", ConfigurationManager.AppSettings["API_KEY"]);
                request.AddHeader("Content-Type", "multipart/form-data");

                //Agregar archivos
                request.AddFile("reporte", txt_JsonFilePath.Text);
                request.AddFile("cerFile", txt_cerFilePath.Text);
                //request.AddFile("keyFile", txt_keyFilePath.Text);

                //Otros parametros
                request.AddParameter("selloDigital_b64", selloDigital);
                request.AddParameter("permiso", txt_permiso.Text);

                //request.AddJsonBody(newUserData);
                //TODO: Modelar la respuesta
                var response = await clientCNE.ExecutePostAsync(request);  //Request is ready

                // Handle the response
                if (response.IsSuccessful)
                {
                    Console.WriteLine("Request successful!");
                    Console.WriteLine($"Status Code: {response.StatusCode}");
                    Console.WriteLine($"Content: {response.Content}");
                    // The deserialized object is in response.Data
                    // Console.WriteLine($"Name: {response.Data?.Name}, Salary: {response.Data?.Salary}, Age: { response.Data?.Age}");
                    txt_Respuesta.Text += "\r\n" + response.Content;
                }
                else
                {
                    txt_Respuesta.Text += $"\r\nRequest failed: {response.ErrorMessage} {response.ErrorException} {response.Content}";

                }
                string fileName = $"CNE_Respuesta_{DateTime.Now.ToString("yyyyMMdd_HHmmss")}.txt";
                string respuestaFilePath = Path.Combine(new FileInfo(txt_JsonFilePath.Text).DirectoryName, fileName);
                File.WriteAllText(respuestaFilePath, txt_Respuesta.Text);

            }
            else
            {
               txt_Respuesta.Text = $"\r\nRevisa que hayas completado todos los campos.\r\n{comentario}";
            }

        }

        private bool ValidarCampos()
        {

            bool completo = true;

            //Validar Archivo JSON
            if (!File.Exists(txt_JsonFilePath.Text))
            {
                completo = false;
                comentario += "Archivo JSON: Selecciona un archivo JSON válido.";
            }

            // Validar Permiso
            if (txt_permiso.Text.Trim() == "")
            {
                completo = false;
                comentario += "\r\nPermiso: Ingresa el permiso";
            }

            // Validad archivo CerFile
            if (!File.Exists(txt_cerFilePath.Text))
            {
                completo = false;
                comentario += "\r\ncerFile: Selecciona un archivo válido.";
            }
            // Validar archivo key
            if (!File.Exists(txt_keyFilePath.Text))
            {
                completo = false;
                comentario += "\r\nkeyFile: Selecciona un archivo válido.";
            }

            // Validar pass
            if (txt_password.Text.Trim() == "")
            {
                completo = false;
                comentario += "\r\nContraseña: Ingresa tu password";
            }

            return completo;

        }

    }
}
