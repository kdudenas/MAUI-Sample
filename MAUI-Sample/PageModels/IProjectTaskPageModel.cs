using CommunityToolkit.Mvvm.Input;
using MAUI_Sample.Models;

namespace MAUI_Sample.PageModels
{
    public interface IProjectTaskPageModel
    {
        IAsyncRelayCommand<ProjectTask> NavigateToTaskCommand { get; }
        bool IsBusy { get; }
    }
}