(function () {
  'use strict';
  angular.module('schoolApp.controllers', ['schoolApp.core'])
    .controller('CourseController', CourseController);

  CourseController.$inject = ['CourseService', 'AuthService', 'EnrollmentService', 'CategoryService'];
  function CourseController(CourseService, AuthService, EnrollmentService, CategoryService) {
    var vm = this;
    vm.courses = [];
    vm.query = ''; vm.creditFilter = ''; vm.sort = 'title'; vm.page = 1; vm.pageSize = 6;
    vm.totalCredits = function () { return vm.courses.reduce(function (sum, c) { return sum + c.credits; }, 0); };
    vm.matches = function (c) { var q = vm.query.toLowerCase(); return (!vm.categoryFilter || c.categoryId === vm.categoryFilter) && (!vm.creditFilter || c.credits === Number(vm.creditFilter)) && ((c.title + ' ' + (c.description || '')).toLowerCase().indexOf(q) !== -1); };
    vm.confirmRemove = function (course) { if (window.confirm('Delete ' + course.title + '?')) vm.remove(course); };
    vm.export = function () { if (!vm.isTeacher()) return; var rows = [['ID','Title','Description','Credits']].concat(vm.courses.filter(vm.matches).map(function(c){return [c.id,c.title,c.description,c.credits];})); var csv = rows.map(function(row){return row.map(function(x){var t=String(x == null ? '' : x); if (/^[=+@\-\t\r]/.test(t)) t="'"+t; return '"'+t.replace(/"/g,'""')+'"';}).join(',');}).join('\r\n'); var url=URL.createObjectURL(new Blob([csv],{type:'text/csv;charset=utf-8'})); var link=document.createElement('a'); link.href=url; link.download='courses.csv'; document.body.appendChild(link); link.click(); link.remove(); setTimeout(function(){URL.revokeObjectURL(url);},1000); };

    vm.form = {};
    vm.editing = false;
    vm.loading = false;
    vm.error = null;
    vm.message = null;

    // role helpers used by the view (ng-if)
    vm.isTeacher = function () { return AuthService.isTeacher(); };
    vm.isStudent = function () { return AuthService.isStudent(); };

    vm.load = load;
    vm.save = save;
    vm.edit = edit;
    vm.cancel = cancel;
    vm.remove = remove;

    vm.categories = []; vm.categoryFilter = null;
    vm.categoryName = function(id) { var c=vm.categories.find(function(x){return x.id===id;}); return c?c.name:'Uncategorized'; };
    CategoryService.getAll().then(function(r){vm.categories=r.data;}).catch(function(){vm.error='Unable to load categories.';});
    vm.enrollments=[]; vm.enrollmentReady=false; vm.enrolling=false;
    vm.isEnrolled=function(id){return vm.enrollments.some(function(e){return e.courseId===id;});};
    vm.loadEnrollments=function(){vm.enrollmentReady=false;return EnrollmentService.getMyCourses().then(function(r){vm.enrollments=r.data;vm.enrollmentReady=true;}).catch(function(e){vm.error=describe(e);});};
    vm.enroll=function(c){if(!vm.isStudent()||!vm.enrollmentReady||vm.enrolling||vm.isEnrolled(c.id))return;vm.enrolling=true;vm.error=null;vm.message=null;return EnrollmentService.enroll(c.id).then(function(){vm.message='Successfully enrolled in '+c.title;return vm.loadEnrollments();}).catch(function(e){vm.error=describe(e);}).finally(function(){vm.enrolling=false;});};
    load(); if(vm.isStudent())vm.loadEnrollments();

    function load() {
      vm.loading = true;
      vm.error = null;
      return CourseService.getAll()
        .then(function (res) { vm.courses = res.data; vm.page = 1; })
        .catch(function (err) { vm.error = describe(err); })
        .finally(function () { vm.loading = false; });
    }

    function save() {
      if (!vm.isTeacher()) { vm.error = 'Only teachers can modify courses.'; return; }
      var op = vm.editing ? CourseService.update(vm.form) : CourseService.create(vm.form);
      var wasEditing = vm.editing;
      return op
        .then(function () {
          vm.message = wasEditing ? 'Course updated.' : 'Course created.';
          vm.error = null;
          cancel();
          return load();
        })
        .catch(function (err) { vm.error = describe(err); });
    }

    function edit(course) { vm.form = angular.copy(course); vm.editing = true; }
    function cancel() { vm.form = {}; vm.editing = false; }

    function remove(course) {
      if (!vm.isTeacher()) { vm.error = 'Only teachers can modify courses.'; return; }
      return CourseService.remove(course.id)
        .then(function () {
          vm.message = 'Course deleted.';
          vm.courses = vm.courses.filter(function (c) { return c.id !== course.id; }); vm.page = 1;
        })
        .catch(function (err) { vm.error = describe(err); });
    }

    function describe(err) {
      if (!err) { return 'Unexpected error.'; }
      if (err.status === 401) { return 'Please log in again.'; }
      if (err.status === 403) { return 'You do not have permission to do that.'; }
      if (err.status === 404) { return 'Course not found.'; }
      if (err.status === -1 || err.status === 0) { return 'Cannot reach the server.'; }
      return (err.data && err.data.message) || 'Something went wrong. Please try again.';
    }
  }
})();
