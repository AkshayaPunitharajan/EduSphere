
(function () {
    'use strict';

    angular.module('schoolApp.controllers')
        .controller('RegisterController', RegisterController);

    RegisterController.$inject = ['AuthService', '$location', '$filter'];

    function RegisterController(AuthService, $location, $filter) {
        var vm = this;

        vm.user = {
            name: '',
            dateOfBirth: null,
            designation: 'Student',
            email: '',
            password: ''
        };

        vm.error = null;

        vm.register = function () {
            vm.error = null;

            var user = angular.copy(vm.user);

            user.dateOfBirth = $filter('date')(
                user.dateOfBirth, 'yyyy-MM-dd'
            );

            return AuthService.register(user)
                .then(function () {
                    alert('Registration successful! Please log in.');
                    $location.path('/login');
                })
                .catch(function (err) {
                    vm.error = (err.data && err.data.message)
                        || 'Registration failed.';
                });
        };
    }
})();
