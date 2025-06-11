/// <binding Clean='clean' />
"use strict";

const gulp = require("gulp"),
    rimraf = require("rimraf"),
    concat = require("gulp-concat"),
    cssmin = require("gulp-cssmin"),
    ts = require('gulp-typescript'),
    uglify = require("gulp-uglify"),
    install = require("gulp-install"),
    tsProject = ts.createProject("tsconfig.json");

//    grunt = require("gulp-grunt");

const paths = {
    node_modules: "./node_modules/",
    bower_modules: "./bower_components/",
    webroot: "./wwwroot/",
    lib: "./wwwroot/lib/"
};


gulp.task('copy-modules', function(done) {
    var nodes = {
        "adminlte": "adminlte/dist/**/*.{js,map,css,ttf,woff,eot}",
        "bootstrap": "bootstrap/dist/**/*.{js,map,css,ttf,svg,woff2,woff,eot}",
        "bootstrap-datepicker": "bootstrap-datepicker/dist/**/*.{js,map,css,ttf,svg,woff2,woff,eot}",

        "font-awesome": "font-awesome5/{css,fonts,webfonts}/*.{css,map,ttf,woff,woff2,eot}",
        "ionicons": "ionicons/{dist,css,fonts}/**/*.{js,map,css,ttf,woff,eot}",
        "jquery-ui": "jquery-ui/{themes,ui,external,images}/**/*.{js,map,css,png}",
        "jquery": "jquery/dist/*.{js,map,css}",
        "chosen-js": "chosen-js/*.{js,css,png}",
        "chart.js": "chart.js/**/*.{js,css,png}",
        "moment": "moment/*.{js,css,png}",
        "respond.js": "respond.js/{dest}/*.{js,css,png}",

        "bootstrap-daterangepicker": "bootstrap-daterangepicker/**/*.{js,css}",

        "signalr": "@microsoft/signalr/dist/browser/*.{js,css}",
        "toastr":"toastr/build/*.{js,css}",

        "jquery-ui-bootstrap": "jquery-ui-bootstrap/**/*.{js,map,css,png}",
        "fastclick": "fastclick/lib/*.{js,map,css}",
        "icheck": "icheck/**/*.{js,map,css,png}",
        "jquery-slimscroll": "jquery-slimscroll/**/*.{js,map,css}",
        "datatables.net": "datatables.net/*/*.{js,css}",
        "datatables.net-bs": "datatables.net-bs/{css,js}/*.{js,css}",
        "jquery-validation": "jquery-validation/{dist,css,js}/*.{js,css}",
        "jquery-validation-unobtrusive": "jquery-validation-unobtrusive/{dist,css,js}/*.{js,css}"

    };
    for (var n in nodes) {
        gulp.src(paths.node_modules + nodes[n]).pipe(gulp.dest(paths.lib + n));
        console.log(paths.node_modules + nodes[n]);
    }

    done();

});
gulp.task('compile_ts', function(done) {

    //    gulp.src(paths.webroot + 'ts/*.ts').pipe(ts()).pipe(gulp.dest(paths.webroot + 'js/'));

    done();
});


gulp.task('install_lib', () => {
    return gulp.src('./package.json').pipe(gulp.dest(paths.webroot + 'lib/')).pipe(
        gulp.src(paths.webroot + 'lib/package.json').pipe(install({ production: true })));
});
paths.js = paths.webroot + "js/**/*.js";
paths.minJs = paths.webroot + "js/**/*.min.js";
paths.css = paths.webroot + "css/**/*.css";
paths.minCss = paths.webroot + "css/**/*.min.css";
paths.concatJsDest = paths.webroot + "js/site.min.js";
paths.concatCssDest = paths.webroot + "css/site.min.css";


gulp.task("clean:js", done => rimraf(paths.concatJsDest, done));
gulp.task("clean:css", done => rimraf(paths.concatCssDest, done));
gulp.task("clean", gulp.series(["clean:js", "clean:css", "compile_ts"]));

// gulp.task("min:js", () => {
//     return gulp.src([paths.js, "!" + paths.minJs], { base: "." })
//         .pipe(concat(paths.concatJsDest))
//         .pipe(uglify())
//         .pipe(gulp.dest("."));
// });

// gulp.task("min:css", () => {
//     return gulp.src([paths.css, "!" + paths.minCss])
//         .pipe(concat(paths.concatCssDest))
//         .pipe(cssmin())
//         .pipe(gulp.dest("."));
// });

/*
* Pipe TypeScript files to JavaScript files into /js directory.
* */
gulp.task("tsproject", function() {
    return tsProject.src().pipe(tsProject()).js.pipe(gulp.dest(paths.webroot + 'js/'));
});

// gulp.task("min", gulp.series(["min:js", "min:css"]));

// A 'default' task is required by Gulp v4
gulp.task("default", gulp.series(["clean", "copy-modules", "tsproject"]));