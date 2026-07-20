using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(MiPrimeraSolucion.UI.Identity.Startup))]
namespace MiPrimeraSolucion.UI.Identity
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
