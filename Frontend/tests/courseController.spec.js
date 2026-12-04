describe('CourseController', function () {
  var $controller, $rootScope, $q, $compile, $templateCache;
  var CourseService, authStub;

  beforeEach(module('schoolApp.controllers'));
  beforeEach(module('templates'));                      // views compiled by karma-ng-html2js
  beforeEach(inject(function (_$controller_, _$rootScope_, _$q_, _$compile_, _$templateCache_) {
    $controller = _$controller_; $rootScope = _$rootScope_; $q = _$q_;
    $compile = _$compile_; $templateCache = _$templateCache_;
    CourseService = jasmine.createSpyObj('CourseService', ['getAll', 'get', 'create', 'update', 'remove']);
    CourseService.getAll.and.returnValue($q.when({ data: [{ id: 1, title: 'DS', description: 'd', credits: 4 }] }));
  }));

  function makeAuth(role) {
    return { isTeacher: function () { return role === 'Teacher'; }, isStudent: function () { return role === 'Student'; } };
  }
  function create(role) {
    authStub = makeAuth(role);
    var scope = $rootScope.$new();
    var ctrl = $controller('CourseController', { $scope: scope, CourseService: CourseService, AuthService: authStub, EnrollmentService: {getMyCourses:function(){return $q.when({data:[]});}}, CategoryService: {getAll:function(){return $q.when({data:[]});}} });
    scope.vm = ctrl;
    $rootScope.$digest();
    return { ctrl: ctrl, scope: scope };
  }
  function render(role) {
    var c = create(role);
    var el = $compile(angular.element('<div>' + $templateCache.get('app/views/courses.html') + '</div>'))(c.scope);
    c.scope.$digest();
    return { el: el[0], ctrl: c.ctrl, scope: c.scope };
  }

  // ---------- successful API response ----------
  it('loads courses on start (success)', function () {
    var c = create('Student');
    expect(CourseService.getAll).toHaveBeenCalled();
    expect(c.ctrl.courses.length).toBe(1);
    expect(c.ctrl.error).toBeNull();
    expect(c.ctrl.loading).toBe(false);
  });

  it('teacher create: calls service, shows message and reloads the list', function () {
    CourseService.create.and.returnValue($q.when({ data: { id: 2 } }));
    var c = create('Teacher');
    c.ctrl.form = { title: 'New', credits: 3 };
    c.ctrl.save(); $rootScope.$digest();
    expect(CourseService.create).toHaveBeenCalledWith({ title: 'New', credits: 3 });
    expect(c.ctrl.message).toBe('Course created.');
    expect(CourseService.getAll.calls.count()).toBe(2);
    expect(c.ctrl.editing).toBe(false);
  });

  it('teacher update: uses update() when editing', function () {
    CourseService.update.and.returnValue($q.when({}));
    var c = create('Teacher');
    c.ctrl.edit(c.ctrl.courses[0]);
    expect(c.ctrl.editing).toBe(true);
    c.ctrl.form.title = 'DS v2';
    c.ctrl.save(); $rootScope.$digest();
    expect(CourseService.update).toHaveBeenCalledWith(jasmine.objectContaining({ id: 1, title: 'DS v2' }));
    expect(c.ctrl.message).toBe('Course updated.');
  });

  it('teacher delete: removes the course from the list', function () {
    CourseService.remove.and.returnValue($q.when({}));
    var c = create('Teacher');
    c.ctrl.remove(c.ctrl.courses[0]); $rootScope.$digest();
    expect(CourseService.remove).toHaveBeenCalledWith(1);
    expect(c.ctrl.courses.length).toBe(0);
  });

  // ---------- error / failure responses ----------
  it('sets a friendly error when loading fails with 500', function () {
    CourseService.getAll.and.returnValue($q.reject({ status: 500, data: { message: 'A database error occurred.' } }));
    var c = create('Student');
    expect(c.ctrl.error).toBe('A database error occurred.');
    expect(c.ctrl.courses.length).toBe(0);
    expect(c.ctrl.loading).toBe(false);
  });

  it('maps 403 to a permission message', function () {
    CourseService.create.and.callFake(function () { return $q.reject({ status: 403 }); });
    var c = create('Teacher');
    c.ctrl.form = { title: 'x', credits: 1 };
    c.ctrl.save(); $rootScope.$digest();
    expect(c.ctrl.error).toBe('You do not have permission to do that.');
  });

  it('maps a network failure (status -1) to a connectivity message', function () {
    CourseService.getAll.and.returnValue($q.reject({ status: -1 }));
    expect(create('Teacher').ctrl.error).toBe('Cannot reach the server.');
  });

  // ---------- role-based behaviour ----------
  it('student cannot save or delete (service is never called)', function () {
    var c = create('Student');
    c.ctrl.form = { title: 'Hack', credits: 1 };
    c.ctrl.save(); c.ctrl.remove({ id: 1 });
    expect(CourseService.create).not.toHaveBeenCalled();
    expect(CourseService.remove).not.toHaveBeenCalled();
    expect(c.ctrl.error).toBe('Only teachers can modify courses.');
  });

  // ---------- role-based UI element visibility (real view template) ----------
  it('TEACHER sees the form plus Edit and Delete buttons', function () {
    var v = render('Teacher');
    expect(v.el.querySelector('form.course-form')).not.toBeNull();
    expect(v.el.querySelectorAll('.btn-edit').length).toBe(1);
    expect(v.el.querySelectorAll('.btn-delete').length).toBe(1);
  });

  it('STUDENT sees the list only: no form, no Edit/Delete buttons', function () {
    var v = render('Student');
    expect(v.el.querySelectorAll('.course-row').length).toBe(1);   // can still read
    expect(v.el.querySelector('form.course-form')).toBeNull();
    expect(v.el.querySelectorAll('.btn-edit').length).toBe(0);
    expect(v.el.querySelectorAll('.btn-delete').length).toBe(0);
  });
});
