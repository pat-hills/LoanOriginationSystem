using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

using LoanOrigination.Application;
using LoanOrigination.Infrastructure;
using LoanOrigination.Domain;
using Unity;
using Unity.Mvc5;
using System.Web.Mvc;

namespace LoanOriginationCreditDecisionSystem
{
    public class MvcApplication : System.Web.HttpApplication
    {
       

        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            RouteConfig.RegisterRoutes(RouteTable.Routes);

            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);

            var container = new UnityContainer();

            // Repositories
            container.RegisterType<ILoanApplicationRepository, InMemoryLoanRepository>();

            // Domain Services
            container.RegisterType<ICreditAssessmentDomainService, CreditAssessmentDomainService>();

            // Application Services
            container.RegisterType<ILoanApplicationService, LoanApplicationService>();

            DependencyResolver.SetResolver(new UnityDependencyResolver(container));
        }
    }
}
