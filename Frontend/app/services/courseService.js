(function () {
  'use strict';
  angular.module('schoolApp.core').factory('CourseService', CourseService);

  CourseService.$inject = ['$http', 'API_URL'];
  function CourseService($http, API_URL) {
    var url = API_URL + '/courses';
    return {
      getAll: function () { return $http.get(url); },
      get: function (id) { return $http.get(url + '/' + id); },
      create: function (course) { return $http.post(url, course); },
      update: function (course) { return $http.put(url + '/' + course.id, course); },
      remove: function (id) { return $http.delete(url + '/' + id); }
    };
  }
})();
