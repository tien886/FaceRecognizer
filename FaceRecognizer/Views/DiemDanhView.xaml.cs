using CommunityToolkit.Maui.Core;
using CommunityToolkit.Maui.Views;
using FaceRecognizer.Models;
using FaceRecognizer.ViewModels;
using System.Diagnostics;
using System.Net.Http.Json;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Threading;

namespace FaceRecognizer.Views;

public partial class DiemDanhView : Popup
{
    private DiemDanhViewModel _vm;
    static List<string> recognized_IDs = new List<string>();
    string saveFolderPath;
    bool isStop = false;
    public DiemDanhView(DiemDanhViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
        _vm = vm;
		vm.setCurrentpopup(this);
        string picturesPath = @"E:\UIT_AUTUMN2025-2026\IT008\FaceRecognizer\FaceRecognizer\FaceRecognizer\Resources\Images";
        saveFolderPath = Path.Combine(picturesPath, "CheckAttendance");
        Directory.CreateDirectory(saveFolderPath);
    }
    //private async Task StartCaptureLoop()
    //{
    //    var vm = BindingContext as DiemDanhViewModel;
    //    while (true)
    //    {
    //        await Task.Delay(500);
    //        await Camera.CaptureImage(CancellationToken.None);
    //        Debug.WriteLine("SENDING IMAGE | 5fps");
    //        if (vm.isStop) break;
    //    }
    //    if (vm.isStop) Camera.StopCameraPreview();
    //}
    private void Camera_MediaCaptured(object sender, MediaCapturedEventArgs e)
    {
        var encodedstring = "";
        try
        {
            string fileName = $"auto.jpg";
            string filePath = Path.Combine(saveFolderPath, fileName);
            using (var fileStream = File.Create(filePath))
            {
                e.Media.CopyTo(fileStream);
                Debug.WriteLine("DONE save image");
            }
            try
            {
                encodedstring = EncodeImageToBase64(filePath);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("ERROR: ", ex);
            }
            var inputdata = new CaptureLoop
            {
                Base64stringCaptureLoop = encodedstring
            };
            _ = SendToFastAPI(inputdata);
            Debug.WriteLine("DONE send image");
        }
        catch (Exception ex)
        {
            Debug.WriteLine("ERROR: ", e);
        }
        
    }
   
    private async Task SendToFastAPI(CaptureLoop inputData)
    {
        try
        {
            using var client = new HttpClient();
            var response = await client.PostAsJsonAsync("http://127.0.0.1:8000/check_attendance", inputData);
            if(response.IsSuccessStatusCode)
            {
                var resultObj = await response.Content.ReadFromJsonAsync<ResultAttendanceCheck>();
                CheckCheckedID(resultObj.User_ID,ref recognized_IDs);
                _vm.setRecognizedIDs(recognized_IDs);
                foreach(var item in resultObj.User_ID)
                {
                    Debug.WriteLine(item);
                }
            }
            Debug.WriteLine($"[AUTO] Upload status: {response.StatusCode}");
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[AUTO] Upload failed: {ex.Message}");
        }
    }

    
    public static string EncodeImageToBase64(string imagePath)
    {
        try
        {
            byte[] imageBytes = File.ReadAllBytes(imagePath);
            string base64String = Convert.ToBase64String(imageBytes);
            return base64String;
        }
        catch (FileNotFoundException)
        {
            Debug.WriteLine($"[AUTO] Image file not found: {imagePath}");
            return null;
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[AUTO] Encoding error: {ex.Message}");
            return null;
        }
    }

    private async void CaptureImageClicked(object sender, EventArgs e)
    {
        try
        {
            isStop = false;
            await Camera.StartCameraPreview(CancellationToken.None);
            while (true)
            {
                await Camera.CaptureImage(CancellationToken.None);
                Debug.WriteLine("SENDING IMAGE | 5fps");
                Task.Delay(5000);
                if (_vm.isStop || isStop) break;
            }
            if (_vm.isStop || isStop) Camera.StopCameraPreview();
        }
        catch(Exception ex)
        {
            Debug.WriteLine("ERROR: ", ex);
        }
    }

    private void StopCaptureClicked(object sender, EventArgs e)
    {
        
        try
        {
            Camera.StopCameraPreview();
            isStop = true;
        }
        catch (Exception ex)
        {
            Debug.WriteLine("ERROR: ", ex);
        }
    }
    private void CheckCheckedID(List<string> Dynamic,ref List<string> Static)
    {
        if(Dynamic.Count == 0 || Static.Count == 0) return;
        foreach (var item in Dynamic)
        {
            if (!Static.Contains(item))
            {
                Static.Add(item);
            }
        }
    }
}