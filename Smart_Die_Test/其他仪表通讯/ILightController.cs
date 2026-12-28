using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_Die_Test
{
    public interface ILightController
    {
        bool OpenChannel(int Channel, int LightValue);

        bool CloseChannel(int Channel);

        bool ReadChannel(int Channel, ref double LightValue);
    }

}
