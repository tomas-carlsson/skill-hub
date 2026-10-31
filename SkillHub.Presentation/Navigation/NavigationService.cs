using Microsoft.UI.Xaml.Controls;
using SkillHub.Presentation.Pages;
using System;

namespace SkillHub.Presentation.Navigation;

internal class NavigationService : INavigationService
{
    private Frame? _frame;
    public bool CanGoBack => _frame?.CanGoBack == true;

    public void GoBack()
    {
        if (_frame is { CanGoBack: true })
            _frame.GoBack();
    }

    public void Initialize(Frame frame)
    {
        _frame = frame;
    }

    void INavigationService.Navigate(AppPage page, string? parameter)
    {
        var frame = _frame ?? throw new InvalidOperationException("Navigation has not been initialized!");

        var nextPage = page switch
        {
            AppPage.Home => typeof(HomePage),

            _ => throw new ArgumentOutOfRangeException($"Unable to navigate to {page}")
        };

        if(frame.CurrentSourcePageType == nextPage && parameter == null ) 
            return;

        if (!frame.Navigate(nextPage, parameter))
            throw new InvalidOperationException($"Unable to navigate to {page}");
    }
}
