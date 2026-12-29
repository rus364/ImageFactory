using ImageFactory.Components;
using ImageFactory.Managers;
using UnityEngine;
using Zenject;

namespace ImageFactory.Installers
{
    internal class IFCoreInstaller : Installer
    {
        public override void InstallBindings()
        {
            // Binding all the interfaces but not the actual type so we don't couple that specific implementation.
            // This allows much more room to change stuff in the future (for example, if we wanted to have a different
            //   sprite loader, all we would have to do is make a new class, follow the implemntation, and change the
            //   type here.)
            // Binding all interfaces also allows us to use the Zenject kernal management interfaces like IInitializable,
            //   IDisposable, and ITickable.

            Container.BindInterfacesAndSelfTo<ImageManager>().AsCached();
            Container.BindInterfacesTo<CachedIFSpriteLoader>().AsCached();
            Container.BindInterfacesTo<SimpleAnimationStateUpdater>().AsCached();
            Container.BindInterfacesAndSelfTo<ResourceLoader>().AsCached();
            Container.BindInterfacesAndSelfTo<MetadataStore>().AsCached();
            Container.Bind<DynamicCacheMediaLoader>().AsSingle();
            Container.Bind<PresentationStore>().AsSingle();
            var local = Container.CreateSubContainer(); local.BindMemoryPool<IFSprite, IFSprite.Pool>().WithInitialSize(5).FromComponentInNewPrefab(ImageTemplate()); Container.Bind<IFSprite.Pool>().FromMethod(_ => local.Resolve<IFSprite.Pool>()).AsCached();
        }

        private IFSprite ImageTemplate()
        {
            GameObject root = new GameObject("IF Image");
            UnityEngine.Object.DontDestroyOnLoad(root);
            IFSprite ifc = root.AddComponent<IFSprite>();
            SpriteRenderer renderer = root.AddComponent<SpriteRenderer>();

            ifc.Setup(renderer);
            root.gameObject.SetActive(false);
            return ifc;
        }
    }
}
