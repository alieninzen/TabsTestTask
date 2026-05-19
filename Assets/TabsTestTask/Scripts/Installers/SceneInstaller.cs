using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class SceneInstaller : MonoInstaller
{
    [SerializeField] private NavigationMenu navigationMenu;

    [Header("Configs")]
    [SerializeField] private ClickerConfig clickerConfig;
    [SerializeField] private EffectsPoolManager effectsPoolManager;
    [SerializeField] private DogManager dogManager;
    public override void InstallBindings()
    {
        Container.Bind<ICoroutineRunner>().To<CoroutineRunner>().FromNewComponentOnNewGameObject().AsSingle();
        Container.Bind<NavigationController>().AsSingle();
        Container.BindInstance(navigationMenu).AsSingle();

        //--web
        Container.Bind<IWebRequestQueue>().To<WebRequestQueue>().AsSingle();

        //---dog
        Container.Bind<DogApiService>().AsSingle();
        Container.Bind<DogListController>().AsSingle();

        // —сылку на DogListView тащим из инспектора (как и ClickerView)
        Container.BindInstance(dogManager).AsSingle();

        //---clicker
        Container.BindInstance(clickerConfig).AsSingle();
        Container.BindInterfacesAndSelfTo<ClickerController>().AsSingle().NonLazy();

        Container.BindInstance(effectsPoolManager).AsSingle();
    }
}
