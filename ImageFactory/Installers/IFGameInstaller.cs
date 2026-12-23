using ImageFactory.Presenters;
using Zenject;

namespace ImageFactory.Installers
{
    internal class IFGameInstaller : Installer
    {
        private readonly Config _config;
        private readonly GameplayCoreSceneSetupData _sceneSetupData;

        public IFGameInstaller(Config config, GameplayCoreSceneSetupData sceneSetupData)
        {
            _config = config;
            _sceneSetupData = sceneSetupData;
        }

        public override void InstallBindings()
        {
            if (!_config.Enabled)
                return;
            if (!_config.IgnoreTextAndHUDs && _sceneSetupData.playerSpecificSettings.noTextsAndHuds)
                return;
            if (!Container.HasBinding<MultiplayerLevelSceneSetupData>())
                Container.BindInterfacesTo<PausePresenter>().AsCached();
            Container.BindInterfacesTo<FullComboPresenter>().AsCached();
            Container.BindInterfacesTo<LastNotePresenter>().AsCached();
            Container.BindInterfacesTo<PercentPresenter>().AsCached();
            Container.BindInterfacesTo<ComboPresenter>().AsCached();
        }
    }
}