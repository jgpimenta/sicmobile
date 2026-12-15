export const environment = {
  apiUrl: 'https://localhost:7198/api',
  govbr: {
    authorizationEndpoint: 'https://rhsso.idp-hml.sp.gov.br/auth/realms/idpsp/protocol/openid-connect/auth',
    tokenEndpoint: 'https://rhsso.idp-hml.sp.gov.br/auth/realms/idpsp/protocol/openid-connect/token',
    clientId: 'selj.lpie',
    redirectUri: 'https://localhost:4200/autenticacao/callback',
    endSessionEndpoint: 'https://rhsso.idp-hml.sp.gov.br/auth/realms/idpsp/protocol/openid-connect/logout',
    postLogoutRedirectUri: 'https://localhost:4200/login',
    scope: 'openid profile email phone govbr_confiabilidades'
  }
};