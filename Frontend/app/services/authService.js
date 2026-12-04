(function () {
  'use strict';
  angular.module('schoolApp.core').factory('AuthService', AuthService);

  AuthService.$inject = ['$http', '$window', 'API_URL'];
  function AuthService($http, $window, API_URL) {
    var KEY = 'school.session';

    function session() {
      try { return JSON.parse($window.localStorage.getItem(KEY)); } catch (e) { return null; }
    }
    function role() { var s = session(); return s ? s.role : null; }

    return {
      login: function (email, password) {
        return $http.post(API_URL + '/auth/login', { email: email, password: password })
          .then(function (res) {
            $window.localStorage.setItem(KEY, JSON.stringify(res.data));
            return res.data;
          });
      },
      register: function (user) {            // { name, dateOfBirth, designation, email, password }
        return $http.post(API_URL + '/auth/register', user).then(function (res) { return res.data; });
      },
      logout: function () { $window.localStorage.removeItem(KEY); },
      updateName: function (name) { var s = session(); if (s) { s.name = name; $window.localStorage.setItem(KEY, JSON.stringify(s)); } },
      getToken: function () { var s = session(); return s ? s.token : null; },
      getName: function () { var s = session(); return s ? s.name : null; },
      getRole: role,
      isAuthenticated: function () { return !!(session() && session().token); },
      isTeacher: function () { return role() === 'Teacher'; },
      isStudent: function () { return role() === 'Student'; }
    };
  }
})();
