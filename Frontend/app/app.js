(function () {
  'use strict';
  angular.module('schoolApp', ['ngRoute', 'schoolApp.core', 'schoolApp.controllers'])
    .config(['$routeProvider', function ($routeProvider) {
      $routeProvider
        .when('/login', { templateUrl: 'app/views/login.html', controller: 'LoginController', controllerAs: 'vm' })
        .when('/register', {
    templateUrl: 'app/views/register.html',
    controller: 'RegisterController',
    controllerAs: 'vm'
})
        .when('/courses', { templateUrl: 'app/views/courses.html', controller: 'CourseController', controllerAs: 'vm', resolve: { auth: requireLogin } })
        .when('/my-courses', { templateUrl: 'app/views/my-courses.html', controller: 'EnrollmentController', controllerAs: 'vm', resolve: { auth: requireLogin } })
        .when('/students', { templateUrl: 'app/views/students.html', controller: 'StudentController', controllerAs: 'vm', resolve: { auth: requireLogin } })
        .when('/categories', { templateUrl: 'app/views/categories.html', controller: 'CategoryController', controllerAs: 'vm', resolve: { auth: requireLogin } })
        .when('/announcements', { templateUrl: 'app/views/announcements.html', controller: 'AnnouncementController', controllerAs: 'vm', resolve: { auth: requireLogin } })
        .when('/analytics', { templateUrl: 'app/views/analytics.html', controller: 'AnalyticsController', controllerAs: 'vm', resolve: { auth: requireLogin } })
        .when('/profile', { templateUrl: 'app/views/profile.html', controller: 'ProfileController', controllerAs: 'vm', resolve: { auth: requireLogin } })
        .otherwise({ redirectTo: '/login' });
    }]);

  requireLogin.$inject = ['AuthService', '$location'];
  function requireLogin(AuthService, $location) {
    if (!AuthService.isAuthenticated()) { $location.path('/login'); }
  }
})();
