(function () {
  'use strict';

  // Core module: constants, HTTP interceptor. Services register themselves on it.
  angular.module('schoolApp.core', [])
    .constant('API_URL', 'https://localhost:56822/api')
    .factory('AuthInterceptor', AuthInterceptor)
    .config(['$httpProvider', function ($httpProvider) {
      $httpProvider.interceptors.push('AuthInterceptor');
    }]);

  AuthInterceptor.$inject = ['$q', '$injector'];
  function AuthInterceptor($q, $injector) {
    return {
      // attach the JWT to every outgoing request
      request: function (config) {
        var token = $injector.get('AuthService').getToken();   // lazy: avoids $http circular dependency
        if (token) {
          config.headers = config.headers || {};
          config.headers.Authorization = 'Bearer ' + token;
        }
        return config;
      },
      // expired / invalid token -> clear session and go to login
      responseError: function (rejection) {
        if (rejection.status === 401 && rejection.config && rejection.config.url.indexOf('/auth/') === -1) {
          $injector.get('AuthService').logout();
          $injector.get('$location').path('/login');
        }
        return $q.reject(rejection);
      }
    };
  }
})();
