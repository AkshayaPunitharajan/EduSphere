describe('CourseService', function () {
  var CourseService, $httpBackend, API;

  beforeEach(module('schoolApp.core'));
  beforeEach(inject(function (_CourseService_, _$httpBackend_, API_URL) {
    CourseService = _CourseService_; $httpBackend = _$httpBackend_; API = API_URL + '/courses';
  }));
  afterEach(function () {
    $httpBackend.verifyNoOutstandingExpectation();
    $httpBackend.verifyNoOutstandingRequest();
  });

  it('getAll() returns the list on a 200 response', function () {
    var result;
    $httpBackend.expectGET(API).respond(200, [{ id: 1, title: 'DS' }, { id: 2, title: 'DB' }]);
    CourseService.getAll().then(function (res) { result = res.data; });
    $httpBackend.flush();
    expect(result.length).toBe(2);
    expect(result[0].title).toBe('DS');
  });

  it('get(id) requests /courses/{id}', function () {
    var result;
    $httpBackend.expectGET(API + '/5').respond(200, { id: 5, title: 'Algo' });
    CourseService.get(5).then(function (res) { result = res.data; });
    $httpBackend.flush();
    expect(result.id).toBe(5);
  });

  it('create() POSTs the course body', function () {
    var course = { title: 'New', credits: 3 };
    $httpBackend.expectPOST(API, course).respond(201, { id: 9, title: 'New', credits: 3 });
    var created;
    CourseService.create(course).then(function (res) { created = res.data; });
    $httpBackend.flush();
    expect(created.id).toBe(9);
  });

  it('update() PUTs to /courses/{id}', function () {
    var course = { id: 4, title: 'Edit', credits: 2 };
    $httpBackend.expectPUT(API + '/4', course).respond(204);
    var status;
    CourseService.update(course).then(function (res) { status = res.status; });
    $httpBackend.flush();
    expect(status).toBe(204);
  });

  it('remove() sends DELETE /courses/{id}', function () {
    $httpBackend.expectDELETE(API + '/4').respond(204);
    CourseService.remove(4);
    $httpBackend.flush();
  });

  it('rejects the promise on a 500 error response', function () {
    var error;
    $httpBackend.expectGET(API).respond(500, { message: 'A database error occurred.' });
    CourseService.getAll().catch(function (e) { error = e; });
    $httpBackend.flush();
    expect(error.status).toBe(500);
    expect(error.data.message).toBe('A database error occurred.');
  });

  it('rejects on 403 when a student tries to create', function () {
    var error;
    $httpBackend.expectPOST(API).respond(403);
    CourseService.create({ title: 'x', credits: 1 }).catch(function (e) { error = e; });
    $httpBackend.flush();
    expect(error.status).toBe(403);
  });
});
