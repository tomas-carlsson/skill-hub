using Microsoft.UI.Xaml.Controls;

namespace SkillHub.Presentation.Navigation;

internal interface INavigationService
{
    bool CanGoBack { get; }
    void Navigate(AppPage page, string? parameter = null);
    void GoBack();
    void Initialize(Frame frame);
}
