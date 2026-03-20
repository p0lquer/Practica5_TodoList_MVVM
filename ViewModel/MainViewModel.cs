using Practica5_TodoList_CristianBeltre20240146;
using Practica5_TodoList_CristianBeltre20240146.Models;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows.Input;
namespace Practica5_TodoList_CristianBeltre20240146.ViewModel;

public class MainViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler PropertyChanged;
    // Colección de tareas
    public ObservableCollection<TareaItem> Tareas { get; set; }
    //(TwoWay binding)
    private string nuevaTarea;
    public string NuevaTarea
    {
        get => nuevaTarea;
        set
        {
            nuevaTarea = value;
            OnPropertyChanged();
            ((Command)AgregarTareaCommand).ChangeCanExecute();
        }
    }
    // Comando para agregar tarea
    public ICommand AgregarTareaCommand { get; set; }
    public MainViewModel()
    {
        Tareas = new ObservableCollection<TareaItem>();

        AgregarTareaCommand = new Command(
       execute: () =>
       {
           if (!string.IsNullOrWhiteSpace(NuevaTarea))
           {
               Tareas.Add(new TareaItem
               {
                   Titulo = NuevaTarea,
                   Completada = false
               });
               NuevaTarea = string.Empty;
           }

       },
       canExecute: () => !string.IsNullOrWhiteSpace(NuevaTarea)
       );
    }

    protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}


