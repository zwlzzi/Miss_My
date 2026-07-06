using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HKING
{
    public class HslHelp
    {
        public static void HslcommunTest_AndVerify()
        {
            if (!HslCommunication.Authorization.SetAuthorizationCode("bdd5f381-23fe-4594-b540-4bfecc456db3"))
            {
                throw new Exception("HslCommunication 授权失败");
            }
        }

        public static void HslControlTest_AndVerify()
        {
            if (!HslControls.Authorization.SetAuthorizationCode("61c35ce1-a594-483d-9eb5-c11e93515134"))
            {
                throw new Exception("HslControls 授权失败");
            }
        }
    }
}
