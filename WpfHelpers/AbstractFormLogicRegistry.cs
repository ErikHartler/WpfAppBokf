 
using WpfHelpers.Views;

namespace WpfHelpers;

/// <summary>Maps a converted form name to its hand-written behaviour.</summary>
public abstract class AbstractFormLogicRegistry
{


    public abstract IFormLogic? For(string formName);
    
     
}
