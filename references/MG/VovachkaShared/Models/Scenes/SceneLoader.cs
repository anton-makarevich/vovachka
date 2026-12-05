using System.Xml.Linq;
using System.Linq;
using Sanet.XNAEngine;
using Sanet.XNAEngine.Sounds;


namespace Vovachka.Scenes
{
    public class SceneLoader
    {

        static XDocument _loadedData;


        public static void LoadScenes(string aspectMod)
        {
            _loadedData = XMLLoader.LoadDocument("Data/Scenes.xml");
            var scenesList=_loadedData.Descendants("Scene").ToList();
            if (scenesList!=null)
                foreach(var query in scenesList)
                {
                    var sceneName = query.Attribute("Name").Value;
                    string contentManagerName=sceneName;
                    var cmAtr = query.Attribute("ContentManager");
                    if (cmAtr != null)
                        contentManagerName = cmAtr.Value;

                    var contetnManager = SceneManager.RenderContext.GetContentManager(SceneManager.RenderContext.GlobalContentManager.RootDirectory + "\\Scenes\\" + contentManagerName);

                    switch (query.Attribute("Type").Value)
                    {
                        case "Home":
                            SceneManager.AddGameScene(
                                new HomeScene(sceneName, contetnManager)
                                {
                                    SceneData=XMLLoader.LoadDocument(string.Format("Data/Scenes/{1}/{0}.xml",sceneName,aspectMod))
                                });
                            break;
                        case "Level11":
                            SceneManager.AddGameScene(
                                new Level11Scene(sceneName, contetnManager)
                                {
                                    SceneData = XMLLoader.LoadDocument(string.Format("Data/Scenes/{1}/{0}.xml", sceneName, aspectMod))
                                });
                            break;
                    }
                }

            var soundsList=_loadedData.Descendants("Sound").ToList();
            if (soundsList != null)
            {
                foreach (var query in soundsList)
                    SoundsProvider.AddSound(query.Attribute("Name").Value);
            }
            var songsList = _loadedData.Descendants("Song").ToList();
            if (songsList != null)
            {
                foreach (var query in songsList)
                    SoundsProvider.AddSong(query.Attribute("Name").Value);
            }

            var fontsList = _loadedData.Descendants("Font").ToList();
            if (fontsList != null)
            {
                foreach (var query in fontsList)
                    FontsProvider.AddFont(query.Attribute("Name").Value);
            }
               
        }

        

    }
}
