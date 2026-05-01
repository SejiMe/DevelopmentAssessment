using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace api.common.features
{
    public interface IFeature
    {
        void ConfigureServices(IServiceCollection services);
    }
}
