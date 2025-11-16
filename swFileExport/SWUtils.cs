
using System;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using SldWorks;
using SwConst;
enum SwDocumentTypes {
    swDocNONE,
    swDocPART,
    swDocASSEMBLY,
    swDocDRAWING,
    swDocSDM,
    swDocLAYOUT,
    swDocSM,
}
public class SWUtils {

    public const string PrtDoc = ".SLDPRT";
    public const string AsmDoc = ".SLDASM";
    public const string DrwDoc = ".SLDDRW";

    static ISldWorks ISwApp;
    public static ISldWorks GetSwApp() {

        if(ISwApp != null) return ISwApp;
        try {
            if(!IsSolidWorksRunning) return null;
            ISwApp = (ISldWorks)Marshal.GetActiveObject("SldWorks.Application");
        } catch(Exception) {

            throw new Exception("failed to find SOLIDWORKS.");
        }

        return ISwApp;
    }
    public static bool IsSolidWorksRunning => Process.GetProcessesByName("SLDWORKS").Length != 0;


    /// <summary>
    /// 启用或禁用高效模式
    /// </summary>
    public static void SetPerformanceMode(bool suppress, IModelDoc2 model = null) {

        var enable = !suppress;
        var swApp = GetSwApp();
        if(model != null && model.GetTitle() == swApp.IActiveDoc2.GetTitle()) {
            // 图形界面刷新
            model.IActiveView.EnableGraphicsUpdate = enable;
            //
            model.FeatureManager.EnableFeatureTree = enable;
            //
            model.FeatureManager.EnableFeatureTreeWindow = enable;
        }
        swApp.DocumentVisible(enable, (int)swDocumentTypes_e.swDocPART);
        swApp.DocumentVisible(enable, (int)swDocumentTypes_e.swDocASSEMBLY);
        swApp.DocumentVisible(enable, (int)swDocumentTypes_e.swDocDRAWING);

        swApp.EnableBackgroundProcessing = suppress;
        swApp.UserControl = enable;
    }
}


