using Cam3DlistResult;
using HalconDotNetDD2Ddetect;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Missile.Global;

namespace Missile.Help
{
    public class JsonHelp
    {
        /// <summary>
        /// 升序进行排列
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public static List<Defect2Dinfo> JsonChange2D( string str)
        {
            List<Defect2Dinfo> camera2DResult = new List<Defect2Dinfo> ();
            var Results = JsonConvert.DeserializeObject<List<Defect2Dinfo>>(str);
            //var obj = camera2DResult.OrderBy(u => u.numY).ToList();
             //Results.Sort((a, b) => a.numX.CompareTo(b.numX));
            return Results;
        }

        /// <summary>
        /// 升序进行排列
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public static List<CameraDefectCoordinates> JsonChange3D(string str)
        {
            List<CameraDefectCoordinates> camera3DResult = new List<CameraDefectCoordinates>();
            var Results = JsonConvert.DeserializeObject<List<CameraDefectCoordinates>>(str);
            //var obj = camera2DResult.OrderBy(u => u.numY).ToList();
            //Results.Sort((a, b) => a.numX.CompareTo(b.numX));
            return Results;
        }
    }
}
