(function () {
  'use strict';
  angular.module('schoolApp.controllers')
    .controller('LoginController', LoginController)
    .controller('NavController', NavController);

  LoginController.$inject = ['AuthService', '$location'];
  function LoginController(AuthService, $location) {
    var vm = this;
    vm.credentials = { email: '', password: '' };
    vm.error = null;
    vm.login = function () {
      vm.error = null;
      return AuthService.login(vm.credentials.email, vm.credentials.password)
        .then(function () { $location.path('/courses'); })
        .catch(function (err) {
          vm.error = (err.data && err.data.message) || 'Login failed.';
        });
    };
  }

  NavController.$inject = ['AuthService', '$location'];
  function NavController(AuthService, $location) {
    var vm = this;
    vm.isAuthenticated = AuthService.isAuthenticated;
    vm.name = AuthService.getName;
    vm.role = AuthService.getRole;
    vm.logout = function () { AuthService.logout(); $location.path('/login'); };
  }
})();
