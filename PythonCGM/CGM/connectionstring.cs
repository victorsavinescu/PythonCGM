#define PY_SSIZE_T_CLEAN
# include <Python.h>

static PyMethodDef deque_methods[] = {
    // ...
    {"pop", (PyCFunction)deque_pop, METH_NOARGS, pop_doc},
    // ...
}

static PyMethodDef pysqlite_row_methods[] = {
    {"keys", (PyCFunction)pysqlite_row_keys, METH_NOARGS,
        PyDoc_STR("Returns the keys of the row.")},
    {NULL, NULL}
};

int func(int a, int Py_UNUSED(b)) { return a; }

int set_all(PyObject* target, PyObject* item)
{
    Py_ssize_t i, n;

    n = PyObject_Length(target);
    if (n < 0)
        return -1;
    for (i = 0; i < n; i++)
    {
        PyObject* index = PyLong_FromSsize_t(i);
        if (!index)
            return -1;
        if (PyObject_SetItem(target, index, item) < 0)
        {
            Py_DECREF(index);
            return -1;
        }
        Py_DECREF(index);
    }
    return 0;
}

long sum_list(PyObject* list)
{
    Py_ssize_t i, n;
    long total = 0, value;
    PyObject* item;

    n = PyList_Size(list);
    if (n < 0)
        return -1; /* Not a list */
    for (i = 0; i < n; i++)
    {
        item = PyList_GetItem(list, i); /* Can't fail */
        if (!PyLong_Check(item)) continue; /* Skip non-integers */
        value = PyLong_AsLong(item);
        if (value == -1 && PyErr_Occurred())
            /* Integer too big to fit in a C long, bail out */
            return -1;
        total += value;
    }
    return total;
}

long sum_sequence(PyObject* sequence)
{
    Py_ssize_t i, n;
    long total = 0, value;
    PyObject* item;
    n = PySequence_Length(sequence);
    if (n < 0)
        return -1; /* Has no length */
    for (i = 0; i < n; i++)
    {
        item = PySequence_GetItem(sequence, i);
        if (item == NULL)
            return -1; /* Not a sequence, or other failure */
        if (PyLong_Check(item))
        {
            value = PyLong_AsLong(item);
            Py_DECREF(item);
            if (value == -1 && PyErr_Occurred())
                /* Integer too big to fit in a C long, bail out */
                return -1;
            total += value;
        }
        else
        {
            Py_DECREF(item); /* Discard reference ownership */
        }
    }
    return total;
}

int incr_item(PyObject* dict, PyObject* key)
{
    /* Objects all initialized to NULL for Py_XDECREF */
    PyObject* item = NULL, *const_one = NULL, *incremented_item = NULL;
    int rv = -1; /* Return value initialized to -1 (failure) */

    item = PyObject_GetItem(dict, key);
    if (item == NULL)
    {
        /* Handle KeyError only: */
        if (!PyErr_ExceptionMatches(PyExc_KeyError))
            goto error;

        /* Clear the error and use zero: */
        PyErr_Clear();
        item = PyLong_FromLong(0L);
        if (item == NULL)
            goto error;
    }
    const_one = PyLong_FromLong(1L);
    if (const_one == NULL)
        goto error;

    incremented_item = PyNumber_Add(item, const_one);
    if (incremented_item == NULL)
        goto error;

    if (PyObject_SetItem(dict, key, incremented_item) < 0)
        goto error;
    rv = 0; /* Success */
    /* Continue with cleanup code */

error:
    /* Cleanup code, shared by success and failure path */

    /* Use Py_XDECREF() to ignore NULL references */
    Py_XDECREF(item);
    Py_XDECREF(const_one);
    Py_XDECREF(incremented_item);

    return rv; /* -1 for error, 0 for success */
}

// Function using METH_O calling convention
static PyObject*
my_function(PyObject* module, PyObject* arg)
{
    int value;
    if (!PyArg_Parse(arg, "i:my_function", &value))
    {
        return NULL;
    }
    // ... use value ...
}

static PyObject* weakref_ref(PyObject* self, PyObject* args)
{
    PyObject * object;
    PyObject* callback = NULL;
    PyObject* result = NULL;

    if (PyArg_UnpackTuple(args, "ref", 1, 2, &object, &callback))
    {
        result = PyWeakref_NewRef(object, callback);
    }
    return result;
}

PyMutex mutex;

PyObject* add_entry(weakmap_key_type* key, PyObject* value)
{
    PyUnstable_EnableTryIncRef(value);
    weakmap_type weakmap = ...;
    PyMutex_Lock(&mutex);
    weakmap_add_entry(weakmap, key, value);
    PyMutex_Unlock(&mutex);
    Py_RETURN_NONE;
}

PyObject* get_value(weakmap_key_type* key)
{
    weakmap_type weakmap = ...;
    PyMutex_Lock(&mutex);
    PyObject* result = weakmap_find(weakmap, key);
    if (PyUnstable_TryIncRef(result))
    {
        // `result` is safe to use
        PyMutex_Unlock(&mutex);
        return result;
    }
    // if we get here, `result` is starting to be garbage-collected,
    // but has not been removed from the weakmap yet
    PyMutex_Unlock(&mutex);
    return NULL;
}

// tp_dealloc function for weakmap values
void value_dealloc(PyObject* value)
{
    weakmap_type weakmap = ...;
    PyMutex_Lock(&mutex);
    weakmap_remove_value(weakmap, value);

    ...
    PyMutex_Unlock(&mutex);
}

PyObject* tp_call(PyObject* callable, PyObject* args, PyObject* kwargs);

def verify_structure(memlen, itemsize, ndim, shape, strides, offset):
    "Verify that the parameters represent a valid array within"
       "the bounds of the allocated memory:"
           "char* mem: start of the physical memory block"
           "memlen: length of the physical memory block"
           "offset: (char*)buf - mem"
    if offset % itemsize:
        return False
    if offset < 0 or offset+itemsize > memlen:
        return False
    if any(v % itemsize for v in strides):
        return False

    if ndim <= 0:
        return ndim == 0 and not shape and not strides
    if 0 in shape:
        return True

    imin = sum(strides[j]*(shape[j]-1) for j in range(ndim)
               if strides[j] <= 0)
    imax = sum(strides[j]*(shape[j]-1) for j in range(ndim)
               if strides[j] > 0)

    return 0 <= offset+imin and offset+imax+itemsize <= memlen

    void *get_item_pointer(int ndim, void *buf, Py_ssize_t *strides,
                       Py_ssize_t *suboffsets, Py_ssize_t *indices) {
    char *pointer = (char*)buf;
    int i;
    for (i = 0; i < ndim; i++) {
        pointer += strides[i] * indices[i];
        if (suboffsets[i] >=0 ) {
            pointer = *((char**)pointer) + suboffsets[i];
        }
    }
    return (void*)pointer;
}

int32_t value;
Py_ssize_t bytes = PyLong_AsNativeBytes(pylong, &value, sizeof(value), -1);
if (bytes < 0)
{
    // Failed. A Python exception was set with the reason.
    return NULL;
}
else if (bytes <= (Py_ssize_t)sizeof(value))
{
    // Success!
}
else
{
    // Overflow occurred, but 'value' contains the truncated
    // lowest bits of pylong.
}

Py_ssize_t expected = PyLong_AsNativeBytes(pylong, NULL, 0, -1);
if (expected < 0)
{
    // Failed. A Python exception was set with the reason.
    return NULL;
}
assert(expected != 0);  // Impossible per the API definition.
uint8_t* bignum = malloc(expected);
if (!bignum)
{
    PyErr_SetString(PyExc_MemoryError, "bignum malloc failed.");
    return NULL;
}
// Safely get the entire value.
Py_ssize_t bytes = PyLong_AsNativeBytes(pylong, bignum, expected, -1);
if (bytes < 0)
{  // Exception has been set.
    free(bignum);
    return NULL;
}
else if (bytes > expected)
{  // This should not be possible.
    PyErr_SetString(PyExc_RuntimeError,
        "Unexpected bignum truncation after a size check.");
    free(bignum);
    return NULL;
}
// The expected success given the above pre-check.
// ... use bignum ...
free(bignum);

typedef struct {
    double real;
    double imag;
}
Py_complex;

PyObject* key, *value;
Py_ssize_t pos = 0;

while (PyDict_Next(self->dict, &pos, &key, &value))
{
    /* do something interesting with the values... */
    ...
}

PyObject* key, *value;
Py_ssize_t pos = 0;

while (PyDict_Next(self->dict, &pos, &key, &value))
{
    long i = PyLong_AsLong(value);
    if (i == -1 && PyErr_Occurred())
    {
        return -1;
    }
    PyObject* o = PyLong_FromLong(i + 1);
    if (o == NULL)
        return -1;
    if (PyDict_SetItem(self->dict, key, o) < 0)
    {
        Py_DECREF(o);
        return -1;
    }
    Py_DECREF(o);
}

if (PySlice_GetIndicesEx(slice, length, &start, &stop, &step, &slicelength) < 0)
{
    // return error
}

if (PySlice_Unpack(slice, &start, &stop, &step) < 0)
{
    // return error
}
slicelength = PySlice_AdjustIndices(length, &start, &stop, step);

typedef void (*PyCapsule_Destructor)(PyObject *);

static PyMethodDef my_obj_methods[] = {
    // Other methods.
    ...
    {"__class_getitem__", Py_GenericAlias, METH_O|METH_CLASS, "See PEP 585"}
    ...
}

import_curses();  // semi-colon is optional but recommended
if (PyErr_Occurred()) { /* cleanup */ }

{
    typedef int(*predicate_t)(void);
    predicate_t was_setupterm_called = (predicate_t)PyCurses_API[1];
    if (!was_setupterm_called())
    {
        return NULL;
    }
}

{
    typedef int(*predicate_t)(void);
    predicate_t was_initscr_called = (predicate_t)PyCurses_API[2];
    if (!was_initscr_called())
    {
        return NULL;
    }
}

{
    typedef int(*predicate_t)(void);
    predicate_t was_start_color_called = (predicate_t)PyCurses_API[3];
    if (!was_start_color_called())
    {
        return NULL;
    }
}

PyMutex mutex = { 0 };

static PyObject* set_field(MyObject* self, PyObject* value)
{
    Py_BEGIN_CRITICAL_SECTION(self);
    Py_SETREF(self->field, Py_XNewRef(value));
    Py_END_CRITICAL_SECTION();
    Py_RETURN_NONE;
}

int init_python(void)
{
    PyInitConfig* config = PyInitConfig_Create();
    if (config == NULL)
    {
        printf("PYTHON INIT ERROR: memory allocation failed\n");
        return -1;
    }

    // Enable the Python Development Mode
    if (PyInitConfig_SetInt(config, "dev_mode", 1) < 0)
    {
        goto error;
    }

    // Initialize Python with the configuration
    if (Py_InitializeFromInitConfig(config) < 0)
    {
        goto error;
    }
    PyInitConfig_Free(config);
    return 0;

error:
    {
        // Display the error message.
        //
        // This uncommon braces style is used, because you cannot make
        // goto targets point to variable declarations.
        const char* err_msg;
        (void)PyInitConfig_GetError(config, &err_msg);
        printf("PYTHON INIT ERROR: %s\n", err_msg);
        PyInitConfig_Free(config);
        return -1;
    }
}

