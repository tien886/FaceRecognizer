
using CommunityToolkit.Maui.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Diagnostics;

namespace FaceRecognizer.ViewModels;

public partial class DiemDanhViewModel : ObservableObject
{
    private readonly IServiceProvider _serviceProvider;
    [ObservableProperty]
    private List<string> recognized_IDs = new List<string>();
    private Popup? _currentpopup;
    public bool isStop = false;
    public DiemDanhViewModel(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }
    public void setRecognizedIDs(List<string> ids)
    {
        Recognized_IDs = ids;
        Debug.WriteLine("Recognized_IDs in ViewModel:");
        foreach(var item in Recognized_IDs)
        {
            Debug.WriteLine(item);
        }
    }
    public void setCurrentpopup(Popup popup)
    {
        _currentpopup = popup;
    }
    [RelayCommand]
    public async Task ClosePopup()
    {
        isStop = true;
        if (_currentpopup != null)
            _currentpopup.Close();
    }

}
