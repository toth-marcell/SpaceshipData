using Avalonia.Controls;
using Avalonia.Platform.Storage;
using CommunityToolkit.Mvvm.Input;
using SpaceshipData.Models;

namespace SpaceshipData.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    public string Name { get => name; set { name = value; OnPropertyChanged(); } }
    private string name;
    public int Price { get => price; set { price = value; OnPropertyChanged(); } }
    private int price;
    public int JumpRange { get => jumpRange; set { jumpRange = value; OnPropertyChanged(); } }
    private int jumpRange;
    public int Size { get => size; set { size = value; OnPropertyChanged(); } }
    private int size;
    public int CargoSpace { get => cargoSpace; set { cargoSpace = value; OnPropertyChanged(); } }
    private int cargoSpace;
    public RelayCommand SaveCommand { get; set; }
    public RelayCommand LoadCommand { get; set; }
    MainModel Model;
    TopLevel TopLevel;

    public MainViewModel() { }
    public MainViewModel(MainModel model, TopLevel topLevel)
    {
        Model = model;
        TopLevel = topLevel;
        SaveCommand = new RelayCommand(Save);
        LoadCommand = new RelayCommand(Load);
        Model.SpaceshipChanged += Model_SpaceshipChanged;
    }
    private void Model_SpaceshipChanged(object? sender, SpaceshipEventArgs e)
    {
        Name = e.Spaceship.Name;
        Price = e.Spaceship.Price;
        JumpRange = e.Spaceship.JumpRange;
        Size = e.Spaceship.Size;
        CargoSpace = e.Spaceship.CargoSpace;
    }
    async void Save()
    {
        var file = await TopLevel.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions()
        {
            Title = "Save Spaceship",
            FileTypeChoices = [new FilePickerFileType("txt") { Patterns = ["*.txt"] }],
            SuggestedFileName = "spaceship"
        });
        if (file is not null)
        {
            Model.Save(new Spaceship(Name, Price, JumpRange, Size, CargoSpace), file.Path.AbsolutePath);
        }
    }
    async void Load()
    {
        var files = await TopLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Load Spaceship",
            FileTypeFilter = [new FilePickerFileType("txt") { Patterns = ["*.txt"] }],
            SuggestedFileName = "spaceship.txt",
            AllowMultiple = false,
        });
        if (files.Count > 0)
        {
            Model.Load(files[0].Path.AbsolutePath);
        }
    }
}
