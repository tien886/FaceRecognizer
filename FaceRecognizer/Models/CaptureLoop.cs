
using System.Text.Json.Serialization;

namespace FaceRecognizer.Models;

public class CaptureLoop
{
    [JsonPropertyName("Base64stringFaceOfUser")]
    public string Base64stringCaptureLoop { get; set; }
}
