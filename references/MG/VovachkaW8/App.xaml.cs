using Vovachka.Settings;
using Vovachka.Utils;
using Windows.ApplicationModel;
using Windows.ApplicationModel.Activation;
using Windows.UI.Xaml;

// The Blank Application template is documented at http://go.microsoft.com/fwlink/?LinkId=234227

namespace VovachkaW8
{
    /// <summary>
    /// Provides application-specific behavior to supplement the default Application class.
    /// </summary>
    sealed partial class App : Application
    {
        /// <summary>
        /// Initializes the singleton application object.  This is the first line of authored code
        /// executed, and as such is the logical equivalent of main() or WinMain().
        /// </summary>
        public App()
        {
            InitializeComponent();
            Suspending += OnSuspending;
        }

        GamePage _gamePage;
        UserRequestPage _userRequestPage;

        CustomNavigator _navigator;

        /// <summary>
        /// Invoked when the application is launched normally by the end user.  Other entry points
        /// will be used when the application is launched to open a specific file, to display
        /// search results, and so forth.
        /// </summary>
        /// <param name="args">Details about the launch request and process.</param>
        protected override void OnLaunched(LaunchActivatedEventArgs args)
        {
            _navigator = new CustomNavigator();

            AppSettings.Init(new LocalSettings());
            
            NavigationContext.Initialize(_navigator);


            _gamePage = Window.Current.Content as GamePage;

            // Do not repeat app initialization when the Window already has content,
            // just ensure that the window is active
            if (_gamePage == null)
            {
                // Create a main GamePage
                _gamePage = new GamePage(args);

                if (args.PreviousExecutionState == ApplicationExecutionState.Terminated)
                {
                    // TODO: Load state from previously suspended application
                }

                // Place the GamePage in the current Window
                Window.Current.Content = _gamePage;
            }
            PlatformActions.OnBackNavigation += PlatformActions_OnBackNavigation;

            _navigator.NameRequest += OnUserRequest;
            // Ensure the current window is active
            Window.Current.Activate();
        }

        void OnUserRequest()
        {
            if (_userRequestPage == null)
                _userRequestPage = new UserRequestPage();
            _userRequestPage.Refresh();
            Window.Current.Content = _userRequestPage;
            Window.Current.Activate();
        }

        /// <summary>
        /// Invoked when application execution is being suspended.  Application state is saved
        /// without knowing whether the application will be terminated or resumed with the contents
        /// of memory still intact.
        /// </summary>
        /// <param name="sender">The source of the suspend request.</param>
        /// <param name="e">Details about the suspend request.</param>
        private void OnSuspending(object sender, SuspendingEventArgs e)
        {
            var deferral = e.SuspendingOperation.GetDeferral();
		
            deferral.Complete();
        }

        void PlatformActions_OnBackNavigation()
        {
            Window.Current.Content = _gamePage;
            Window.Current.Activate();
        }
    }
}
