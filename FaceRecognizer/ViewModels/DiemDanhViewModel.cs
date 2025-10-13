
using CommunityToolkit.Maui.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Diagnostics;

namespace FaceRecognizer.ViewModels;

public partial class DiemDanhViewModel : ObservableObject
{
    private readonly IServiceProvider _serviceProvider;
    public ObservableCollection<string> RecognizedIDs { get; set; }
    private Popup? _currentpopup;
    public bool isStop = false;
    public DiemDanhViewModel(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        RecognizedIDs = new ObservableCollection<string>();
    }
    public void AddRecognizedID(string reg_id)
    {

        if(!RecognizedIDs.Contains(reg_id))
        {
            RecognizedIDs.Add(reg_id);
        }
        Debug.WriteLine("Recognized_IDs in ViewModel:");
        foreach(var item in RecognizedIDs)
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
