namespace ChudoObuv.Views;

/// <summary>Экран приложения, отображаемый в главном окне.</summary>
public interface IScreen
{
    string ScreenTitle { get; }

    /// <summary>Вызывается при каждом показе экрана (в том числе при возврате назад).</summary>
    void OnShown();
}
