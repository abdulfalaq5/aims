using Aims.Application.Repositories;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace HCML.Web.Providers
{
    public class CustomWindowsAuthenticationProvider : ISimpleRoleProvider
    {
        public CustomWindowsAuthenticationProvider(IUnitOfWork unitOfWork)
        {
            this._unitOfWork = unitOfWork;
        }
        private IUnitOfWork _unitOfWork;

        public Task<ICollection<string>> GetUserRolesAsync(string userName)
        {
            
            ICollection<string> result = new string[0];
            string[] user = userName.Split("\\");
            Serilog.Log.Debug($"Find user :{user[1]} in users table.");
            var roles = _unitOfWork.UserMod.GetRolesForUser(user[1]);
            if (roles != null)
                result = roles.Select(d => d.Role).ToArray();


            return Task.FromResult(result);
        }
    }

    public class AuthMode
    {
        public const string Windows = "Windows";
        public const string Form = "Form";
        public static string Mode = string.Empty;
    }

    /// <summary>
    /// Defines the base functionality of the class used to provide applicative roles for a user when using the simple role
    /// authorization.
    /// </summary>
    public interface ISimpleRoleProvider
    {
        #region Public Methods

        /// <summary>
        /// Loads and returns the role names for a given user name.
        /// </summary>
        /// <param name="userName">The login name of the user for which to return the roles.</param>
        /// <returns>
        /// A collection of <see cref="string" /> that describes the roles assigned to the user;
        /// An empty collection of no roles are assigned to the user.
        /// </returns>
        /// <remarks>
        ///     <para>Beware that this method is called for each controller call. It might impact performance.</para>
        ///     <para>
        ///     If Windows authentication is used, the passed <paramref name="userName" />
        ///     is the full user name including the domain or machine name (e.g "CostroDomain\JohnDoe" or
        ///     "JOHN-WORKSTATION\JohnDoe").
        ///     </para>
        ///     <para>
        ///     The returned roles names can be used to restrict access to controllers using the <see cref="AuthorizeAttribute" />
        ///     (<c>[Authorize(Roles="...")]</c>
        ///     </para>
        /// </remarks>
        Task<ICollection<string>> GetUserRolesAsync(string userName);

        #endregion
    }

    /// <summary>
    /// Provides the extension methods to enable and register the simple role authentication on an Asp.Net Core web site.
    /// </summary>
    public static class SimpleRoleAuthorizationServiceCollectionExtensions
    {
        #region Public Static Methods

        /// <summary>
        /// Activates simple role authorization for Windows authentication for the ASP.Net Core web site.
        /// </summary>
        /// <typeparam name="TRoleProvider">The <see cref="Type"/> of the <see cref="ISimpleRoleProvider"/> implementation that will provide user roles.</typeparam>
        /// <param name="services">The <see cref="IServiceCollection"/> onto which to register the services.</param>
        public static void AddSimpleRoleAuthorization<TRoleProvider>(this IServiceCollection services)
            where TRoleProvider : class, ISimpleRoleProvider
        {
            services.AddScoped<ISimpleRoleProvider, TRoleProvider>();
            services.AddTransient<IClaimsTransformation, SimpleRoleAuthorizationTransform>();
        }

        #endregion
    }

    /// <summary>
    /// Implements a <see cref="IClaimsTransformation" /> that uses a <see cref="ISimpleRoleProvider" /> to fetch and apply
    /// applicative roles
    /// for a user.
    /// <para>
    /// To use, you need to implement a class that inherit from <see cref="ISimpleRoleProvider" /> and use the
    /// <see cref="SimpleRoleAuthorizationServiceCollectionExtensions.AddSimpleRoleAuthorization{TRoleProvider}" /> extension
    /// method
    /// in the <c>ConfigureServices</c> method of the <c>Startup</c> class to enable the simple role authorization and
    /// associate your simple role provider implementation.
    /// </para>
    /// </summary>
    public class SimpleRoleAuthorizationTransform : IClaimsTransformation
    {
        #region Private Fields

        private static readonly string RoleClaimType = ClaimTypes.Role;//  $"http://{typeof(SimpleRoleAuthorizationTransform).FullName.Replace('.', '/')}/role";
        private readonly ISimpleRoleProvider _roleProvider;

        #endregion

        #region Public Constructors

        public SimpleRoleAuthorizationTransform(ISimpleRoleProvider roleProvider)
        {
            _roleProvider = roleProvider ?? throw new ArgumentNullException(nameof(roleProvider));
        }

        #endregion

        #region Public Methods

        public async Task<ClaimsPrincipal> TransformAsync(ClaimsPrincipal principal)
        {
            // Cast the principal identity to a Claims identity to access claims etc...
            var oldIdentity = (ClaimsIdentity)principal.Identity;

            // "Clone" the old identity to avoid nasty side effects.
            // NB: We take a chance to replace the claim type used to define the roles with our own.
            var newIdentity = new ClaimsIdentity(
                oldIdentity.Claims,
                oldIdentity.AuthenticationType,
                oldIdentity.NameClaimType,
                RoleClaimType);
            

            // Fetch the roles for the user and add the claims of the correct type so that roles can be recognized.
            var roles = await _roleProvider.GetUserRolesAsync(newIdentity.Name);
            if (roles.Count > 0)
            {      newIdentity.AddClaims(roles.Select(r => new Claim(RoleClaimType, r)));
                // Create and return a new claims principal
                return new ClaimsPrincipal(newIdentity);
            }
            Serilog.Log.Error($"Roles not found for user : { newIdentity.Name }.");
            return new ClaimsPrincipal();

            
        }

        #endregion

    }

    //public class SIMSUSerPrincipal
    //{

    //    private UserDto _user = new UserDto();
    //    public UserDto GetSIMSUser(ClaimsPrincipal identity)
    //    {
    //        _user.IsAuthenticated = identity.Identity.IsAuthenticated;
    //        _user.Username= identity.Identity.Name;
    //        _user.RoleNames = identity.Claims.Where(d => d.Type == ClaimTypes.Role).Select(d => d.Value).ToArray();
    //        _user.CreatedOn = identity.Claims.Where(d => d.Type.Equals("CreatedOn")).Select(d => d.Value).FirstOrDefault();
    //        return _user;
    //    }
    //}
}
