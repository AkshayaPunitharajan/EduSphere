describe('AuthInterceptor (HTTP interceptor)', function () {
  var $http, $httpBackend, AuthService, $window, API;

  beforeEach(module('schoolApp.core'));
  beforeEach(inject(function (_$http_, _$httpBackend_, _AuthService_, _$window_, API_URL) {
    $http = _$http_; $httpBackend = _$httpBackend_; AuthService = _AuthService_; $window = _$window_; API = API_URL;
    $window.localStorage.setItem('school.session', JSON.stringify({ token: 'tok-1', role: 'Teacher', name: 'T' }));
  }));
  afterEach(function () { $window.localStorage.removeItem('school.session'); });

  it('adds the Bearer token to outgoing requests', function () {
    $httpBackend.expectGET(API + '/courses', function (h) { return h.Authorization === 'Bearer tok-1'; }).respond(200, []);
    $http.get(API + '/courses');
    $httpBackend.flush();
  });

  it('clears the session on a 401 from a protected endpoint', function () {
    $httpBackend.expectGET(API + '/courses').respond(401);
    $http.get(API + '/courses').catch(angular.noop);
    $httpBackend.flush();
    expect(AuthService.isAuthenticated()).toBe(false);
  });
});
