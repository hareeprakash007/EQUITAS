(function ($) {
    let pluginName = 'jsAmountInput';

    let numberRegex = /(?:(^\-$)|(^\-[0-9]$)|(^\-[0-9]\.$)|(^\-[0-9]\.[0-9]+$)|(^[0-9]$)|(^[0-9]\.$)|(^[0-9]\.[0-9]+$)|(^\-[1-9][0-9]+$)|(^\-[1-9][0-9]+\.$)|(^\-[1-9][0-9]+\.[0-9]+$)|(^[1-9][0-9]+$)|(^[1-9][0-9]+\.$)|(^[1-9][0-9]+\.[0-9]+$))/;
    

    let setCaretPosition = function (input, selectionStart, selectionEnd) {
        if (input.setSelectionRange) {
            input.focus();
            input.setSelectionRange(selectionStart, selectionEnd);
        } else if (input.createTextRange) {
            var range = input.createTextRange();
            range.collapse(true);
            range.moveEnd('character', selectionEnd);
            range.moveStart('character', selectionStart);
            range.select();
        }
    };
    
    let trimChar=function(str, char) {
            var start = 0;
            var end = str.length;
            end -= 1;
            while (str[start] == char) {
                start++;
            }
            while (str[end] == char) {
                end--;
            }
            return (start > 0 || end < str.length - 1) ? str.substr(start, end - start + 1) : str;
        }

    let initPlugin = function (data) {
		let $inputBox=$(this);
        let oldText = "";
        let oldCaretPosition = 0;
        let keyReleased = true;
        $inputBox.on("input keydown keyup", function (e) {
            if (e.type == "input") {
            		let tempVal=trimChar(this.value," ");
                if (tempVal.length > 0) {
                    if (numberRegex.test(tempVal)) {
                        //	console.log("Valid");
                        this.value = tempVal;
                    } else {
                        //console.log("Invalid");
                        this.value = oldText;
                        setCaretPosition($inputBox[0], oldCaretPosition, oldCaretPosition)
                    }
                }
            }
            if (e.type == "keydown") {
                if (!keyReleased) {
                    e.preventDefault();
                    return;
                }
                if (keyReleased) {
                    keyReleased = false;
                }
                if (!((e.keyCode >= 48 && e.keyCode <= 57) || (e.keyCode >= 96 && e.keyCode <= 105) || (e.keyCode >= 37 && e.keyCode <= 40) || e.keyCode == 109 || e.keyCode == 110 || (e.keyCode == 189 && e.key=='-') || (e.keyCode == 173 && e.key=='-') || e.keyCode == 190 || e.keyCode == 8 || e.keyCode == 46 || e.keyCode == 46)) {
                    //console.log("Other keys entered");
                    e.preventDefault();
                } else {
                    oldText = this.value;
                    oldCaretPosition = e.target.selectionStart;
                    //console.log("Valid keys entered");
                }
                console.log("KeyDown>>",e.key,this.value, e.keyCode);
            }
            if (e.type == "keyup") {
                if (!keyReleased) {
                    keyReleased = true;
                }
                if (this.value.length > 0) {
                    if (numberRegex.test(this.value)) {
                        //console.log("Valid");
                        oldText = this.value;
                        oldCaretPosition = e.target.selectionStart;
                    } else {
                        //console.log("Invalid");
                        this.value = oldText;
                        setCaretPosition($inputBox[0], oldCaretPosition, oldCaretPosition)
                    }
                }
            }
            //this.value = this.value.replace(/[^\d]/g,'');
        });
    };

    let methods = {
        init: function (options) {
            //"this" is a jquery object on which this plugin has been invoked.
            return this.each(function (index) {
                let $this = $(this);
                let data = $this.data(pluginName);
                // If the plugin hasn't been initialized yet
                if (!data) {
                    let settings = {
                        decimalUpto: null,
                        negativeAllowed: true
                    };

                    if (options) {
                        $.extend(true, settings, options);
                    }

                    $this.data(pluginName, {
                        target: $this,
                        settings: settings
                    });

                    var $this2 = $(this);
                    var data2 = $this.data(pluginName);

                    initPlugin.call($this2, data2);
                }
            });
        },
        destroy: function () {
            return this.each(function (index) {
                var $this = $(this);
                var data = $this.data(pluginName);
                $this.removeData();
            });
        }
    };
    $.fn[pluginName] = function (method) {
        if (methods[method]) {
            return methods[method].apply(this, Array.prototype.slice.call(arguments, 1));
        } else if (typeof method === 'object' || !method) {
            return methods.init.apply(this, arguments);
        } else {
            $.error('Method ' + method + ' does not exist in jQuery.' + pluginName);
        }
    };
}(jQuery));