using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HKING.process
{
    public class BaseModule
    {
        public bool m_bIgnore = false;//是否忽略执行
        public BaseModule()
        {

        }
        public virtual void DoAction()
        {

        }
    }
    public delegate int StepActionHandler(int lastStep);
}
