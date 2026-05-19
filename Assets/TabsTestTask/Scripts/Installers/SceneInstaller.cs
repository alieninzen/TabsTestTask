using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class SceneInstaller : MonoInstaller
{
    [Header("Configs")]
    [SerializeField] private ClickerConfig clickerConfig;
    [Header("Views")]
    [SerializeField] private DogView dogManager;
    [SerializeField] private WeatherView weatherView;
    [SerializeField] private EffectsPoolManager effectsPoolManager;
    [Header("Global UI")]
    [SerializeField] private NavigationMenu navigationMenu;
    [SerializeField] private GlobalPreloader globalPreloader;
    public override void InstallBindings()
    {
        //---tabs
        Container.Bind<NavigationController>().AsSingle();
        Container.BindInstance(navigationMenu).AsSingle();

        //---web
        Container.BindInterfacesAndSelfTo<WebRequestQueue>().AsSingle();
        Container.BindInstance(globalPreloader).AsSingle();

        //---dog
        Container.Bind<DogApiService>().AsSingle();
        Container.Bind<DogListController>().AsSingle();
        Container.BindInstance(dogManager).AsSingle();

        //---weather
        Container.Bind<WeatherApiService>().AsSingle();
        Container.BindInterfacesAndSelfTo<WeatherController>().AsSingle();
        Container.BindInstance(weatherView).AsSingle();

        //---clicker
        Container.BindInstance(clickerConfig).AsSingle();
        Container.BindInterfacesAndSelfTo<ClickerController>().AsSingle().NonLazy();

        //---
        Container.BindInstance(effectsPoolManager).AsSingle();
        Container.Bind<ICoroutineRunner>().To<CoroutineRunner>().FromNewComponentOnNewGameObject().AsSingle();
    }
}
