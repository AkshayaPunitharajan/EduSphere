module.exports = function (config) {
  config.set({
    basePath: '',
    frameworks: ['jasmine'],
    files: [
      'node_modules/angular/angular.js',
      'node_modules/angular-mocks/angular-mocks.js',
      'app/core.js',
      'app/services/*.js',
      'app/controllers/courseController.js',
      'app/controllers/categoryController.js',
      'app/controllers/enrollmentController.js',
      'app/controllers/studentController.js',
      'app/controllers/loginController.js',
      'app/controllers/registerController.js',
      'app/views/*.html',          // compiled into $templateCache for role-based UI tests
      'tests/*.spec.js'
    ],
    preprocessors: { 'app/views/*.html': ['ng-html2js'] },
    ngHtml2JsPreprocessor: { moduleName: 'templates' },
    browsers: ['ChromeHeadless'],
    reporters: ['progress'],
    singleRun: true
  });
};
